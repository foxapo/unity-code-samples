using UnityEngine;

namespace _Core
{
    public static class _G
    {
        public static Game GetGame()
        {
            return Game.Instance;
        }
    }

    public enum SceneType
    {
        None,
        Player,
        UI,
        Level
    }

    public enum GameState
    {
        None,
        Running,
        Paused,
        Finished,
        TimeUp,
        Caught,
        MainMenu
    }

    public enum ItemType
    {
        _None,
        Food,
        Medical,
        Money,
        Tool,
        Drink,
        Key,
        _Count
    }
    
    public enum UI_CursorType
    {
        Default,
        Grab,
        Clue,
        Key,
        Locked,
        Money
    }

    public enum InventorySlot
    {
        Hands,
        Inventory
    }

    public class Constants
    {
        public const float GRAVITY = -9.81f;
    }

    public class Globals
    {
    }


    public static class Animations
    {
        public static class Params
        {
            public static readonly int XVelocity = Animator.StringToHash("xVelocity");
            public static readonly int YVelocity = Animator.StringToHash("yVelocity");
            public static readonly int IsCrouch = Animator.StringToHash("isCrouch");
            public static readonly int IsHeavy = Animator.StringToHash("isHeavy");
        }
    }

    public static class Events
    {
        public static class Game
        {
            public const string PlayerChanged = "Game_PlayerChanged";
            public const string GameStateChanged = "Game_GameStateChanged";
            public const string SceneLoaded = "Game_SceneLoaded";
            public const string ScoreChanged = "Game_ScoreChanged";
        }

        public static class UI
        {
            public const string InteractionChanged = "UI_InteractionChanged";
            public const string OnInventoryItemClicked = "UI_OnInventoryItemClicked";
            public const string OnInventoryItemInHandsClicked = "UI_OnInventoryItemInHandsClicked";
            public const string RequestStartGame = "UI_RequestStartGame";
            public const string RequestPauseGame = "UI_RequestPauseGame";
            public const string RequestResumeGame = "UI_RequestResumeGame";
            public const string RequestRestartGame = "UI_RequestRestartGame";
            public const string RequestFinishLevel = "UI_RequestFinishLevel";
            public const string CursorTypeChanged = "UI_CursorTypeChanged";
            public const string RequestTutorialOpen = "UI_RequestTutorialOpen";
        }
    }
    
    
}