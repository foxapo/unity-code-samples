Game Module — Overview

Responsibilities
- Game-specific entity implementations and systems: player control, NPC behaviors, interactions and world-specific logic.
- Provides concrete Actions used in gameplay (take, process loot, open/close), and default visual helpers.

Key files to inspect
- Assets/Scripts/_Game/Systems/ — player and NPC systems, controllers
- Assets/Scripts/_Game/Entity/ — concrete entity implementations (PlayerEntity, NPCEntity, ItemEntity, RobotEntity, InteractableEntity)
- Assets/Scripts/_Game/Actions/ — action implementations that rely on Core's ActionRuntime
- Assets/Scripts/_Game/Default/ — visual helpers and in-scene components

Extraction checklist
- For each system, list dependencies (what Core services they use), update frequency and events handled.
- For each entity, list serialized model fields and how they differ from Core bases.
- Capture example usages: how to spawn a `RobotEntity`, how item pickups are resolved.

Implementation notes
- Game module should be treated as the "feature layer"; keep dependencies on Core minimal and favor SO-driven configuration where reasonable.
- Action scripts under `_Game/Actions` are good examples of how to implement new gameplay actions.

## Extracted summaries (concise)

### Entities
- `PlayerEntity` (Assets/Scripts/_Game/Entity/PlayerEntity.cs)
  - Responsibilities: concrete player entity that ticks all its registered entity systems when the game is running; registers itself into `Game`.
  - Key API: `GetInputSystem()`, `GetController()`, `EnterLootStation(LootStationEntity)`, `ExitLootStation(LootStationEntity)`, `GetCenteredPosition()`.
  - Lifecycle:
    - `EntityInitialized()` hooks inventory drop events and calls `_G.GetGame().RegisterPlayer(this)`.
    - `Start()` registers for `Events.Game.GameStateChanged`.
    - `Update()` manually calls `system.OnTick(dt)` for all its systems while `GameState.Running`.

- `NPCEntity` / `RobotEntity` (Assets/Scripts/_Game/Entity/NPCEntity.cs, RobotEntity.cs)
  - `NPCEntity` responsibilities: base runtime NPC that ticks its systems each frame while running and listens for global game state changes.
  - `RobotEntity` responsibilities: robot-specific NPC; listens to `NPCDetectionSystem.StatusChanged` to play alarm sounds and forwards `GameState` into its systems (`RobotController`, `NPCDetectionSystem`, `NPCPathSystem`).

- `ItemEntity` (Assets/Scripts/_Game/Entity/ItemEntity.cs)
  - Responsibilities: runtime representation of a spawned item (`InventoryItemInstance`) with particles tinted via `MaterialPropertyBlock`.

- `LootStationEntity` (Assets/Scripts/_Game/Entity/LootStationEntity.cs)
  - Responsibilities: drop-off station where dropped items are collected and processed into score.
  - Key API: `OnPlayerEnter()`, `OnPlayerExit()`, `AddItem(ItemEntity)`, `ProcessLoot(EntityBase actor)`.
  - Flow: collects items → animates items to collect points → destroys them → updates score (`Events.Game.ScoreChanged`) and decreases remaining item count via `Game.UnregisterItem()`.

- `DoubleDoorEntity` (Assets/Scripts/_Game/Entity/DoubleDoorEntity.cs)
  - Responsibilities: door with open/close/lock/unlock state and audio feedback.
  - Key API: `Open()`, `Close()`, `Lock()`, `Unlock()`; key requirements via `GetKeyItem()` and `ShouldDestroyKeyOnUse()`.

### Systems
- `PlayerController` (Assets/Scripts/_Game/Systems/PlayerController.cs)
  - Responsibilities: movement + camera follow + aim point + animator parameters; runs only when activated via game state.
  - Key behaviors:
    - Reads movement via `InputSystem_Actions.Player.Move.ReadValue<Vector2>()` each frame.
    - Smooths move/look input, computes world-space move direction from camera, rotates character, and moves via `CharacterController.Move`.
    - Maintains `_lastAimPoint` by raycasting from pointer position; exposed via `GetAimPoint()`.
  - Integration notes:
    - Subscribes to look/free-look/crouch and inventory attach/detach on `GameState.Running`.
    - Uses animator params `_Core.Animations.Params.XVelocity` / `YVelocity` and toggles heavy/crouch layers.

- `PlayerInteraction` (Assets/Scripts/_Game/Systems/PlayerInteraction.cs)
  - Responsibilities: finds nearest interactable entity in range, exposes `InteractableChanged` event, and triggers the first available `ActionRuntime` when interact input is performed.
  - Detection: periodic `Physics.OverlapSphereNonAlloc` around `PlayerController.GetAimPoint()`.
  - Click flow:
    1) player presses Interact → `HandleInteract()`
    2) checks focused entity has actions
    3) `EntityInteractionSystem.TryGetActions(_owner, out actions)`
    4) executes `actions[0].StartInteraction(_owner)`.

- `PlayerInventory` (Assets/Scripts/_Game/Systems/PlayerInventory.cs)
  - Responsibilities: player-specific inventory; binds UI events, manages "hands" attachment transform, scales backpack mesh based on item count.
  - Key API: `HasKeyItem(InventoryItem item, bool autoDestroy=false)`, overrides `AttachEntity` / `DetachEntity` for hands.
  - UI integration: registers for `Events.UI.OnInventoryItemClicked` and `Events.UI.OnInventoryItemInHandsClicked` to drop items.

- `NPCDetectionSystem` (Assets/Scripts/_Game/Systems/NPCDetectionSystem.cs)
  - Responsibilities: periodic detection of player/items within a vision cone (horizontal + vertical FOV), with obstacle line-of-sight raycast.
  - Key API / state: `DetectedPlayer`, `LastSeenPlayerPosition`, `HasLastSeenPlayerPosition`, `StatusChanged`.
  - Cooldown behavior: when player disappears, enters `Alerted` state and only clears `DetectedPlayer` after `_lostPlayerCooldown` seconds.

- `NPCPathSystem` (Assets/Scripts/_Game/Systems/NPCPathSystem.cs)
  - Responsibilities: NavMesh-driven patrol and chase behavior.
  - Key behaviors:
    - Patrols between `_pathNodes`; random chance to idle at nodes for 3–5 seconds.
    - Reacts to detection `StatusChanged` to switch between patrol (Calm), go-to-last-seen (Alerted), and chase (Aggressive).
    - Rotates manually (agent updateRotation off), keeps yaw-only rotation; optional pitch/tilt is delegated elsewhere.

- `RobotEyeSystem` (Assets/Scripts/_Game/Systems/RobotEyeSystem.cs)
  - Responsibilities: status feedback via material overrides on the eye renderer.
  - Implementation: uses `MaterialPropertyBlock` (cheap and per-renderer) to set `_BaseColor`, `_Color`, `_EmissionColor` without instantiating materials.

### Actions (representative)
- `ActionTake` (Assets/Scripts/_Game/Actions/ActionTake.cs)
  - Responsibilities: pick up `ItemEntity` into the actor inventory.
  - Flow: validates actor hands empty → `EntityInventorySystem.TakeItemToInventory(item.GetInventoryItem())` → tween scale → destroy item entity on success.
  - Cursor: `UI_CursorType.Grab`.


## Key runtime flows (high-level)

- Player loop
  - `Game` sets `GameState.Running` → `PlayerEntity.Update()` ticks all its systems.

- Interaction → Action
  1) `PlayerInteraction` scans for nearby entities (sphere overlap).
  2) When a valid entity with actions is found, UI is notified via `InteractableChanged`.
  3) Interact input triggers `ActionRuntime.StartInteraction(actor)`.

- NPC vision → chase
  1) `NPCDetectionSystem` scans overlaps and validates horiz+vert FOV.
  2) Line-of-sight is validated via raycast against obstacle mask.
  3) Status transitions: Calm → Aggressive when player seen; Aggressive → Alerted on loss; Alerted → Calm after cooldown.
  4) `NPCPathSystem` reacts to status to patrol/chase/go-to-last-seen.
