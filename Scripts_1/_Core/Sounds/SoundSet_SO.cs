using UnityEngine;

namespace _Core.Sounds
{
    [CreateAssetMenu(fileName = "SoundSet_SO", menuName = "Soundset")]
    public class SoundSet_SO : ScriptableObject
    {
        [SerializeField] private AudioClip[] _clips;

        public AudioClip GetRandomClip()
        {
            if (_clips == null || _clips.Length == 0)
            {
                return null;
            }

            int index = Random.Range(0, _clips.Length);
            return _clips[index];
        }

        public AudioClip[] Clips => _clips;
    }
}