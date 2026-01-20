UI Module — Overview

Responsibilities
- Visual presentation of game state: inventory, interactions, menus, timers and in-game overlays.
- Provides UI bindings that convert `InventoryItem` and entity data into UI views.

Key files to inspect
- Assets/Scripts/_UI/UI_Manager.cs — screen registration and navigation
- Assets/Scripts/_UI/UI_System.cs — base class for UI systems bound to game events
- Assets/Scripts/_UI/UI_InventorySystem.cs and UI_InventoryItem.cs — inventory UI and mapping
- Other UI screens: `UI_MainMenuSystem`, `UI_PauseSystem`, `UI_GameFinishSystem`, `UI_GameOverSystem`, `UI_TimerSystem`, `UI_TutorialSystem`

Extraction checklist
- For each UI system: public API (Open, Close, Update), prefab and scene requirements
- For UI_InventoryItem: how item icons are loaded and how thumbnail textures are used
- Event subscriptions used to update UI from Core/game events

Notes
- UI code should not directly own game state; use events or system APIs from Core to query current data.
- Consider documenting thumbnail generation flow (Editor tools vs runtime loading) for the item icons.

## Extracted summaries (concise)

- `UI_System` (Assets/Scripts/_UI/UI_System.cs)
  - Responsibilities: base class for all UI modules; stores a Player owner reference and provides show/hide via CanvasGroup alpha tween.
  - Key API: `SetOwner(EntityBase owner)` (called by `UI_Manager`), `OnGameIsRunning()`, `OnGameIsNotRunning()`, `OnTick(float dt)`.
  - Notes: uses DOTween to animate `_canvasGroup.alpha` and toggles `gameObject.SetActive` based on alpha.

- `UI_Manager` (Assets/Scripts/_UI/UI_Manager.cs)
  - Responsibilities: registers UI systems in a `TypeRegistry<UI_System>`, forwards owner to systems when the player changes, ticks systems while the game is running, and controls cursor visuals.
  - Inputs/Events:
    - Listens: `Events.Game.PlayerChanged`, `Events.Game.GameStateChanged`, `Events.UI.CursorTypeChanged`, `Events.UI.RequestTutorialOpen`.
    - Input: binds Pause input (`InputSystem_Actions.Player.Pause`) to dispatch pause/resume requests.
  - Cursor: maps `UI_CursorType` → `Texture2D/Hotspot` and calls `Cursor.SetCursor(...)`.

- `UI_InventorySystem` (Assets/Scripts/_UI/UI_InventorySystem.cs)
  - Responsibilities: builds inventory slot UI at runtime based on `EntityInventorySystem.GetInventorySize()` and binds inventory events to UI.
  - Binding:
    - Subscribes to `EItemAdded`, `EItemRemoved`, `EItemAttached`, `EItemDetached` and updates `UI_InventoryItem` views.

- `UI_InteractionSystem` (Assets/Scripts/_UI/UI_InteractionSystem.cs)
  - Responsibilities: displays a tooltip near the player's aim position and updates cursor type based on the current interactable's first available action.
  - Binding: subscribes to `PlayerInteraction.InteractableChanged`.
  - Note: `GetProviderType()` returns `typeof(EntityInteractionSystem)` (so you fetch it by that type key in `UI_Manager`).

- `UI_PauseSystem` (Assets/Scripts/_UI/UI_PauseSystem.cs)
  - Responsibilities: pause menu state; dispatches resume requests and can quit the application.
  - `IsActive` gate is used by `UI_Manager` to avoid opening pause when another menu (tutorial) is active.

- `UI_TimerSystem` (Assets/Scripts/_UI/UI_TimerSystem.cs)
  - Responsibilities: shows remaining time by calling `Game.GetRemainingTime(out minutes, out seconds)` each tick.


## UI ↔ gameplay integration (how it fits)

- Ownership binding
  - `Game.RegisterPlayer(...)` dispatches `Events.Game.PlayerChanged` → `UI_Manager` receives and calls `system.SetOwner(player)` for all UI systems.

- Update loop
  - `UI_Manager.Update()` calls `system.OnTick(dt)` only while `GameState.Running`.

- Event-driven updates
  - Inventory updates are pushed from `EntityInventorySystem` events (`EItemAdded/EItemRemoved` etc.).
  - Interactions are pushed from `PlayerInteraction.InteractableChanged`.

- Cursor state
  - `UI_InteractionSystem` sets cursor type based on `ActionRuntime.CursorType`.
  - Cursor textures are configured in `UI_Manager`.
