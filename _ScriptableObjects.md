ScriptableObjects — Overview

Responsibilities
- Data-driven configuration and reusable assets (Action definitions, Level templates, Sound sets, Item data).

Key files to inspect
- Assets/Scripts/_ScriptableObjects/LevelTemplate.asset and related SOs
- Assets/Scripts/_Core/Sounds/SoundSet_SO.cs — sound pack SO
- Any `Action*.asset` under `_ScriptableObjects/Actions` if present

Extraction checklist
- For each ScriptableObject: fields, validation rules, and how the runtime consumes them.
- Document folder and naming conventions (if any) required by runtime code.
- Example creation flow: creating a new InventoryItem SO and linking it to an ItemEntity.

Notes
- For items, document thumbnail/icon expectations and how they are used by `UI_InventoryItem`.
- If Editor utilities generate or mutate SOs, document those tools and their side-effects (file creation, naming conventions).
