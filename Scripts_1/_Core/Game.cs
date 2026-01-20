using System;
using System.Collections;
using System.Collections.Generic;
using _Common;
using _Core.Entity;
using _Core.Sounds;
using _Core.System;
using _Game.Entity;
using _Game.Systems;
using Cysharp.Threading.Tasks;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Core
{
    [Serializable]
    public struct SceneSettings
    {
        public string SceneName;
        public bool IsMainScene;
        public bool LoadOnStart;
        public SceneType SceneType;
    }

    [Serializable]
    public struct LevelInstance
    {
        public int RequiredScore;
        public int TimeLimit;
        public int SecondsElapsed;
        public int SecondsRemaining;
    }

    public class Game : MonoBehaviourSingletonPersistent<Game>
    {
        private PlayerEntityBase _player;

        [SerializeField] private SceneSettings _uiScene;
        [SerializeField] private SceneSettings _playerScene;

        [SerializeField] private LevelTemplate _currentLevel;
        [SerializeField] private GameState _gameState = GameState.None;

        private Transform _spawnPoint;
        private LevelInstance _levelInstance;
        private float _timeInterval = 1.0f;
        private float _timeSinceLastInterval = 0.0f;
        private InputSystem_Actions _input;

        private int _totalItemsCount = 0;
        private int _levelMultiplier = 1;

        private List<ItemEntity> _spawnedItems = new List<ItemEntity>();
        private List<ItemEntity> _droppedItems = new List<ItemEntity>();


        // ================================  Sound control ================================ 

        [SerializeField] private AudioClip _gameOverClip;
        
        [SerializeField] private AudioSource _gameAudioSource;
        [SerializeField] private AudioSource _musicAudioSource;
        [SerializeField] private SoundSet_SO[] _musicSoundSets;

        [SerializeField] private float _fadeTime = 0.1f;
        [SerializeField] private float _pauseCutoff = 350f;
        [SerializeField] private float _menuCutoff = 800f;
        [SerializeField] private float _actionCutoff = 22000f;

        private AudioLowPassFilter _musicLowPass;
        private Coroutine _musicCrossfadeCoroutine;
        private int _currentAudioSetIndex = 0;

        public void SetMusicForState(GameState state, float fadeDuration, bool isResume = false)
        {
            if (isResume)
            {
                return;
            }
            
            if (_musicAudioSource == null)
            {
                return;
            }

            if (state == GameState.None)
            {
                _currentAudioSetIndex = (_currentAudioSetIndex + 1) % _musicSoundSets.Length;
            }

            AudioClip target = null;
            float targetCutoff = 22000f;
            switch (state)
            {
                case GameState.Caught:
                    _musicLowPass.cutoffFrequency = _pauseCutoff;
                    break;
                case GameState.Finished:
                case GameState.TimeUp:
                case GameState.MainMenu:
                    target = _musicSoundSets[_currentAudioSetIndex].Clips[0];
                    targetCutoff = _menuCutoff; // muffle in menu
                    break;
                case GameState.Running:
                    target = _musicSoundSets[_currentAudioSetIndex].Clips[1];
                    targetCutoff = _actionCutoff;
                    break;
                default:
                    break;
            }

            if (!target)
            {
                return;
            }

            if (_musicCrossfadeCoroutine != null)
                StopCoroutine(_musicCrossfadeCoroutine);
            _musicCrossfadeCoroutine = StartCoroutine(CrossfadeMusic(_musicAudioSource, target, targetCutoff, Mathf.Max(0.01f, fadeDuration)));
        }

        private IEnumerator CrossfadeMusic(AudioSource src, AudioClip newClip, float targetCutoff, float duration)
        {
            float half = duration * 0.5f;
            float startVol = src.volume;
            float startCutoff = _musicLowPass != null ? _musicLowPass.cutoffFrequency : 22000f;
            float t = 0f;

            // Fade out and adjust cutoff towards target
            while (t < half)
            {
                t += Time.deltaTime;
                float f = Mathf.Clamp01(t / half);
                src.volume = Mathf.Lerp(startVol, 0f, f);
                if (_musicLowPass != null)
                    _musicLowPass.cutoffFrequency = Mathf.Lerp(startCutoff, targetCutoff, f);
                yield return null;
            }

            src.Stop();
            src.clip = newClip;
            src.Play();

            t = 0f;
            while (t < half)
            {
                t += Time.deltaTime;
                float f = Mathf.Clamp01(t / half);
                src.volume = Mathf.Lerp(0f, startVol, f);
                // keep cutoff at target during fade-in
                if (_musicLowPass != null)
                    _musicLowPass.cutoffFrequency = targetCutoff;
                yield return null;
            }

            src.volume = startVol;
            if (_musicLowPass != null)
                _musicLowPass.cutoffFrequency = targetCutoff;
            _musicCrossfadeCoroutine = null;
        }

        // ================================ Music control end ================================


        public InputSystem_Actions GetInput() => _input;

        public LevelInstance GetLevel() => _levelInstance;

        public override void Awake()
        {
            base.Awake();
            _input = new InputSystem_Actions();
            _input.Enable();

            if (_musicAudioSource != null)
            {
                _musicLowPass = _musicAudioSource.GetComponent<AudioLowPassFilter>();
                if (_musicLowPass == null)
                    _musicLowPass = _musicAudioSource.gameObject.AddComponent<AudioLowPassFilter>();
                _musicLowPass.cutoffFrequency = 22000f;
            }
        }

        protected override void Start()
        {
            InitStart();
            EventDispatcher.RegisterEvent(Events.UI.RequestStartGame, StartLevel);
            EventDispatcher.RegisterEvent(Events.UI.RequestPauseGame, () => { HandleUIRequestPauseGame(true); });
            EventDispatcher.RegisterEvent(Events.UI.RequestResumeGame, () => { HandleUIRequestPauseGame(false); });
            EventDispatcher.RegisterEvent(Events.UI.RequestRestartGame, HandleUIRequestRestartGame);
            EventDispatcher.RegisterEvent(Events.UI.RequestFinishLevel, HandleUIRequestFinishLevel);
            EventDispatcher.RegisterEvent<int>(Events.Game.ScoreChanged, PlayerTotalScoreUpdated);
            StartMainMenu();
        }

        private void PlayerTotalScoreUpdated(int score)
        {
            if (score >= _levelInstance.RequiredScore && _gameState == GameState.Running)
            {
                _gameState = GameState.Finished;
                DispatchGameState();
            }
        }

        private void HandleUIRequestRestartGame()
        {
            _gameState = GameState.None;
            DispatchGameState();
            InitializeLevelTemplate(_currentLevel);
            StartLevel();
        }

        private void StartMainMenu()
        {
            _gameState = GameState.MainMenu;
            DispatchGameState();
        }

        private void HandleUIRequestPauseGame(bool state)
        {
            if (state)
            {
                PauseGame();
            }
            else
            {
                ResumeGame();
            }
        }

        private void HandleUIRequestFinishLevel()
        {
            // TODO: Implement level progression later, now just restart the level
            _gameState = GameState.None;
            _levelMultiplier++;
            DispatchGameState();
            InitializeLevelTemplate(_currentLevel);
            StartLevel();
        }

        public void RegisterPlayer(PlayerEntityBase playerEntity)
        {
            _player = playerEntity;
            _player.EPlayerDied += OnPlayerDied;
            var playerInventory = _player.GetSystem<EntityInventorySystem>() as PlayerInventory;
            playerInventory.EItemDropped += OnPlayerDroppedItem;
            EventDispatcher.DispatchEvent(Events.Game.PlayerChanged, _player);
        }

        private void OnPlayerDroppedItem(ItemEntity obj)
        {
            if (obj != null)
            {
                _droppedItems.Add(obj);
            }
        }

        private void OnPlayerDied()
        {
            _gameState = GameState.Caught;
            DispatchGameState();
        }

        protected override async void InitStart()
        {
            try
            {
                if (await LoadLevelAsync(_currentLevel))
                {
                    Debug.Log("Level loaded successfully: " + _currentLevel.LevelSceneName);
                    await LoadScene(_uiScene);
                    await LoadScene(_playerScene);
                }
                else
                {
                    Debug.LogError("Failed to load level: " + _currentLevel.LevelSceneName);
                    return;
                }
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }

        private async UniTask<SceneType> LoadScene(SceneSettings sceneSettings)
        {
            try
            {
                var existing = SceneManager.GetSceneByName(sceneSettings.SceneName);
                if (existing.IsValid() && existing.isLoaded)
                {
                    Debug.LogWarning("Scene already loaded: " + sceneSettings.SceneName);
                    return sceneSettings.SceneType;
                }

                var op = SceneManager.LoadSceneAsync(sceneSettings.SceneName, LoadSceneMode.Additive);
                if (op == null)
                    return SceneType.None;

                while (!op.isDone)
                {
                    await UniTask.Yield();
                }

                EventDispatcher.DispatchEvent<SceneType>(Events.Game.SceneLoaded, sceneSettings.SceneType);
                return sceneSettings.SceneType;
            }
            catch (Exception e)
            {
                Debug.LogError($"Error loading scene {sceneSettings.SceneName}: {e.Message}");
                return SceneType.None;
            }
            finally
            {
                // EventDispatcher.DispatchEvent<bool>(Events.Game.LoadingStateChanged, false);
            }
        }

        private async UniTask<bool> LoadLevelAsync(LevelTemplate levelTemplate)
        {
            try
            {
                var existing = SceneManager.GetSceneByName(levelTemplate.LevelSceneName);
                if (existing.IsValid() && existing.isLoaded)
                {
                    Debug.LogWarning("Level already loaded: " + levelTemplate.LevelSceneName);
                    InitializeLevelTemplate(levelTemplate);
                    return true;
                }

                var op = SceneManager.LoadSceneAsync(_currentLevel.LevelSceneName, LoadSceneMode.Additive);
                if (op == null)
                {
                    Debug.LogError("Failed to load level scene: " + _currentLevel.LevelSceneName);
                    return false;
                }

                while (!op.isDone)
                {
                    await UniTask.Yield();
                }

                InitializeLevelTemplate(levelTemplate);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError("Exception while loading level scene: " + e.Message);

                return false;
            }
        }

        private void InitializeLevelTemplate(LevelTemplate levelTemplate)
        {
            _totalItemsCount = 0;
            _levelInstance = new LevelInstance
            {
                RequiredScore = _currentLevel.RequiredScore * _levelMultiplier,
                TimeLimit = _currentLevel.TimeLimit * _levelMultiplier,
                SecondsRemaining = _currentLevel.TimeLimit * _levelMultiplier,
            };
            _timeSinceLastInterval = 0.0f;
            _currentLevel = levelTemplate;

            // First get the spawn point from the level scene
            var level = FindAnyObjectByType<Level>();
            if (level)
            {
                RegisterSpawnPoint(level);
                RespawnItems(level);
            }
        }

        private void RespawnItems(Level level)
        {
            // TODO: This could be moved to a separate game sub system later

            if (_spawnedItems != null && _spawnedItems.Count > 0)
            {
                for (int i = 0; i < _spawnedItems.Count; i++)
                {
                    if (_spawnedItems[i] != null)
                    {
                        Destroy(_spawnedItems[i].gameObject);
                    }
                }
            }

            if (_droppedItems != null && _droppedItems.Count > 0)
            {
                for (int i = 0; i < _droppedItems.Count; i++)
                {
                    if (_droppedItems[i] != null)
                    {
                        Destroy(_droppedItems[i].gameObject);
                    }
                }

                _droppedItems.Clear();
            }

            var itemSpawns = level.GetItemSpawnPoints();
            var items = _currentLevel.Items;
            _totalItemsCount = 0;
            _spawnedItems = new List<ItemEntity>();
            foreach (var spawn in itemSpawns)
            {
                var item = items[UnityEngine.Random.Range(0, items.Count)];
                var entity = item.Spawn(spawn, Quaternion.identity);
                // Debug.Log($"Spawning {item.ItemName} at : " + spawn);
                _spawnedItems.Add(entity);
                _totalItemsCount++;
            }
        }

        private void StartLevel()
        {
            _gameState = GameState.Running;
            _player.SetPositionToSpawnPoint(_spawnPoint);
            DispatchGameState();
        }

        public void RegisterSpawnPoint(Level level)
        {
            Debug.Log("Registering spawn point from level: " + level.gameObject.name);
            _spawnPoint = level.GetSpawnPoint();
        }

        private void Update()
        {
            if (_gameState != GameState.Running)
            {
                return;
            }

            _timeSinceLastInterval += Time.deltaTime;
            if (_timeSinceLastInterval >= _timeInterval)
            {
                _timeSinceLastInterval = 0.0f;
                OnTimeElapsed();
            }
        }

        private void OnTimeElapsed()
        {
            _levelInstance.SecondsElapsed++;
            _levelInstance.SecondsRemaining--;
            if (_levelInstance.SecondsRemaining <= 0)
            {
                _gameState = GameState.TimeUp;
                DispatchGameState();
            }
        }

        private void PauseGame()
        {
            _gameState = GameState.Paused;
            _musicLowPass.cutoffFrequency = _pauseCutoff;
            DispatchGameState();
        }

        private void ResumeGame()
        {
            _gameState = GameState.Running;
            _musicLowPass.cutoffFrequency = _actionCutoff;
            DispatchGameState(true);
        }

        private void DispatchGameState(bool resume = false)
        {
            SetMusicForState(_gameState, _fadeTime, resume);
            PlayeSoundByState(_gameState);
            EventDispatcher.DispatchEvent(Events.Game.GameStateChanged, _gameState);
        }

        private void PlayeSoundByState(GameState gameState)
        {
            switch (gameState)
            {
                case GameState.Caught:
                case GameState.TimeUp:
                    _gameAudioSource.PlayOneShot(_gameOverClip);
                    break;
                case GameState.None:
                case GameState.Running:
                case GameState.Paused:
                case GameState.Finished:
                case GameState.MainMenu:
                default:
                    break;
            }
        }

        public PlayerEntityBase GetPlayer()
        {
            return _player;
        }

        public void PlaySoundOnPosition(AudioClip clip, Vector3 position, float volume = 1.0f)
        {
            AudioSource.PlayClipAtPoint(clip, position, volume);
        }

        public void GetRemainingTime(out int minutes, out int seconds)
        {
            minutes = _levelInstance.SecondsRemaining / 60;
            seconds = _levelInstance.SecondsRemaining % 60;
        }

        public GameState GetGameState()
        {
            return _gameState;
        }

        public void RegisterItemEntity(ItemEntity itemEntity)
        {
            switch (itemEntity.GetInventoryItem().ItemData.ItemType)
            {
                case ItemType._None:
                    break;
                case ItemType.Money:
                    break;
                case ItemType.Food:
                case ItemType.Medical:
                case ItemType.Tool:
                case ItemType.Drink:
                case ItemType.Key:
                    _totalItemsCount++;
                    break;
                case ItemType._Count:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public void UnregisterItem()
        {
            _totalItemsCount--;
            if (_totalItemsCount < 0)
            {
                _totalItemsCount = 0;
            }
        }

        public string GetItemsCount()
        {
            return _totalItemsCount.ToString();
        }
    }
}