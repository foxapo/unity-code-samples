Core Module — Overview

Responsibilities
- Central runtime systems, entity lifecycle management, inventory and action runtime.
- Provides the base classes other modules extend (EntityBase, InventoryBase, ActionRuntime).

Key files to inspect
- Assets/Scripts/_Core/Game.cs — game entry and system registration
- Assets/Scripts/_Core/Globals.cs — global constants and configuration
- Assets/Scripts/_Common/MonoBehaviourSingleton.cs — singleton pattern used by core managers
- Assets/Scripts/_Core/Entity/EntityBase.cs — base entity data and API
- Assets/Scripts/_Core/Entity/PlayerEntityBase.cs, NPCEntityBase.cs, CharacterEntity.cs — entity variants
- Assets/Scripts/_Core/Inventory/InventoryBase.cs, InventoryItem.cs — item model and inventory APIs
- Assets/Scripts/_Core/System/EntityControllerSystem.cs — entity orchestration and update loop
- Assets/Scripts/_Core/Actions/ActionDefinition.cs, ActionRuntime.cs — action definition and execution
- Assets/Scripts/_Core/Level.cs, LevelTemplate.cs, SpawnPoint.cs, ItemSpawner.cs — level & spawn flow

Extraction checklist for each file
1. Responsibilities (single-sentence)
2. Public API: classes, public methods/properties/events
3. Important lifecycle methods (Awake/Start/Update/OnDestroy)
4. Serialized fields and data shapes
5. Interactions with other modules (UI, Game)
6. Extension points (virtual methods, ScriptableObject hooks)

Example flows to document
- Startup: how `Game` wires systems and loads the initial level
- Entity lifecycle: spawn → update (EntityControllerSystem) → despawn
- Inventory flow: add/remove item, how UI gets updates
- Action execution flow: ActionDefinition → ActionRuntime → callbacks

Notes
- Many classes use singletons or dispatcher events — list Instance properties in the API section.
- Consider adding sequence diagrams for Entity spawn and Action execution.

## Extracted summaries (concise)

- `Game` (Assets/Scripts/_Core/Game.cs)
  - Responsibilities: main persistent game manager; loads scenes/levels, manages game state, music and high-level events.
  - Key public API: `RegisterPlayer(PlayerEntityBase)`, `RegisterSpawnPoint(Level)`, `GetPlayer()`, `GetGameState()`, `GetRemainingTime(out int minutes, out int seconds)`, `PlaySoundOnPosition(AudioClip, Vector3, float)`.
  - Lifecycle: `Awake()` initializes input and audio; `Start()` registers event listeners and calls `InitStart()`; `InitStart()` asynchronously loads level and UI/player scenes.
  - Notes: Uses `EventDispatcher` for UI ↔ game requests; uses UniTask for async scene loads.

- `EntityBase` (Assets/Scripts/_Core/Entity/EntityBase.cs)
  - Responsibilities: base MonoBehaviour for all runtime entities; holds a `TypeRegistry<EntitySystemBase>` for per-entity systems and provides lifecycle hooks.
  - Key public API: `GetSystem<T>()`, `GetSystems()`, `SetHasAction(bool)`, `HasActions()`, `GetAudioSource()`; event `EEntityInitialized`.
  - Lifecycle: `Awake()` registers contained `EntitySystemBase` components; `Start()` calls `EntityInitialized()` and fires `EEntityInitialized`.

- `InventoryItem` & `InventoryItemInstance` (Assets/Scripts/_Core/Inventory/InventoryItem.cs)
  - Responsibilities: SO describing a pickable item (prefab, icon, metadata) and a lightweight instance wrapper.
  - Key API: `IconSprite` property (caches a Sprite created from `Texture2D`), `Spawn(Vector3, Quaternion)` creates a runtime `ItemEntity` from `ItemPrefab`.
  - Editor helper: `LoadIcon()` (editor-only) attempts to import a PNG next to the prefab and assign it as the Icon.

- `ItemSpawner` (Assets/Scripts/_Core/ItemSpawner.cs)
  - Responsibilities: small editor/runtime helper to spawn a configured `InventoryItem` at the component position and then destroy itself.
  - Lifecycle: `Start()` spawns item then `DestroyImmediate(gameObject)`.
  - Editor: `RandomizeItem()` selects a random `InventoryItem` from `Assets/Prefabs/Items/`.

- `Level` & `LevelTemplate` (Assets/Scripts/_Core/Level.cs` &` LevelTemplate.cs`)
  - Responsibilities: `Level` is a scene-anchored helper that holds spawn points and can initialize item spawn positions; `LevelTemplate` is a ScriptableObject that lists items to spawn, time/score settings and scene name.
  - Key API: `Level.GetSpawnPoint()`, `Level.GetItemSpawnPoints()`; `LevelTemplate.Items`, `RequiredScore`, `TimeLimit`, `LevelSceneName`.
  - Notes: `Level.Awake()` can strip renderers from level geometry to optimize runtime.

- `EntityInteractionSystem` (Assets/Scripts/_Core/System/EntityInteractionSystem.cs)
  - Responsibilities: holds `ActionTemplate` SOs and creates `ActionRuntime` instances for an owner `EntityBase`.
  - Key API: `GetActions(EntityBase actor)`, `TryGetActions(EntityBase actor, out List<ActionRuntime>)`, `AddAction(ActionTemplate template)`, `ClearActions()`.
  - Notes: when owner is set, runtime action instances are created and owner is marked `HasActions`.

- `EntityInventorySystem` (Assets/Scripts/_Core/System/EntityInventorySystem.cs)
  - Responsibilities: manages an array of `InventoryItemInstance` slots and optionally an `ItemEntity` in hands; raises events on add/remove/attach/detach.
  - Key API: `TakeItemToInventory(InventoryItemInstance)`, `TakeItemToHands(ItemEntity)`, `DetachEntity(InventorySlot, Vector3)`, actions: `EItemAdded`, `EItemRemoved`, `EItemAttached`, `EItemDetached`.
  - Notes: child classes override `OnEntityInitialized` and `OnInventoryChanged` to update visuals or owner state.

- `EntityControllerSystem` (Assets/Scripts/_Core/EntityControllerSystem.cs)
  - Responsibilities: base controller system stub; intended for movement/animation handling. `OnTick(float dt)` is present but empty here.
  - Notes: systems derive from `EntitySystemBase` and are registered on `EntityBase` during Awake.

- `ActionRuntime` (Assets/Scripts/_Core/Actions/ActionRuntime.cs)
  - Responsibilities: runtime wrapper for an `ActionTemplate` (instantiates a runtime ScriptableObject of the concrete action type so actions can hold temporary state per owner).
  - Key API: `ActionCondition(EntityBase actor)`, `StartInteraction(EntityBase actor)`, `EndInteraction(EntityBase actor)`.

- `TypeRegistry<T>`, `EventDispatcher`, `MonoBehaviourSingleton*` (Assets/Scripts/_Common/*)
  - `TypeRegistry<T>`: lightweight provider registry for mapping types → instances. API: `RegisterProvider`, `GetProvider<T>`, `TryGetProvider<T>(out T)`, `Clear()`.
  - `EventDispatcher`: static event bus used across codebase; register/unregister/dispatch helpers for void and typed events. NOTE: it's a simple DynamicInvoke-based dispatcher — document that it assumes main-thread execution and that listeners should be removed when no longer needed.
  - `MonoBehaviourSingleton<T>` & `MonoBehaviourSingletonPersistent<T>`: two singleton helpers. Persistent variant sets `DontDestroyOnLoad` and exposes `InitStart()` hook.

- `ItemEntity` (Assets/Scripts/_Game/Entity/ItemEntity.cs)
  - Responsibilities: represents a spawned pickable item. Holds an `InventoryItem` SO reference, spawns particle visuals and provides `GetInventoryItem()`.
  - Key API: `SetItem(InventoryItem)`, `GetInventoryItem()`.
  - Notes: uses `MaterialPropertyBlock` to tint particle renderers without creating shared material instances.

- `PlayerEntityBase` (Assets/Scripts/_Core/Entity/PlayerEntityBase.cs)
  - Responsibilities: player-specific base; wires `PlayerController` system and exposes `SetPositionToSpawnPoint` and `OnCaughtByEnemy` abstract hooks.
  - Notes: overrides `IsPlayer` property to true and exposes `EPlayerDied` event.

- `UI_InventoryItem` (Assets/Scripts/_UI/UI_InventoryItem.cs)
  - Responsibilities: UI component that binds an `InventoryItemInstance` or `ItemEntity` to an inventory slot view; uses DOTween for small show/hide animations.
  - Key API: `SetItem(InventoryItemInstance)`, `SetItemInHands(ItemEntity)`, `SetIndex(int)`; emits `Events.UI.OnInventoryItemClicked` or `OnInventoryItemInHandsClicked` via `EventDispatcher`.
  - Notes: `InventoryItem.IconSprite` lazily creates a Sprite from the `Texture2D` and is reused — good to avoid repeated Sprite.Create calls at runtime.


---

Next steps
- I will run a quick error check across core scripts to ensure no compile-time problems were introduced and then expand `docs/_Game.md` similarly. If that looks good, I can generate per-class pages or Mermaid sequence diagrams for startup and entity lifecycle.
