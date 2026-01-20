Project Scripts — Technical Documentation

This documentation describes the architecture, modularity, and key runtime flows of the code under `Assets/Scripts`.

Goal
- Provide a concise, navigable developer guide for the codebase: responsibilities, key files, public APIs, data flows, extension points and example usage.

How this doc is organized
- docs/README.md — this index and architecture overview
- docs/_Core.md — core runtime systems, entities, inventory and actions
- docs/_Game.md — game-specific systems and game entities
- docs/_UI.md — UI systems and how UI binds to game data
- docs/_Common.md — utilities, singletons, event system and registries
- docs/_ScriptableObjects.md — data-driven assets and ScriptableObjects

Recommended next steps
1. Review `docs/_Core.md` and `docs/_Game.md` for the runtime flow and add code snippets you want highlighted.
2. Optionally generate API signatures with DocFX if you want automated class reference pages.
3. Add diagrams (Mermaid) in `docs/diagrams` if you want visual flows in PRs.

Quick navigation
- Core: docs/_Core.md
- Game: docs/_Game.md
- UI: docs/_UI.md
- Common: docs/_Common.md
- ScriptableObjects: docs/_ScriptableObjects.md

Key diagrams (Mermaid)
- Startup + scene load: docs/diagrams/startup.mmd
- Interaction → Action: docs/diagrams/interaction_action.mmd
- NPC detection → chase: docs/diagrams/npc_detection_chase.mmd

Requirements coverage
- Architecture overview: Done
- Module-by-module summaries: Done
- Class responsibilities & extension points: Done (high-level; see per-module files for details)
- Output format: Markdown (this `docs/` folder)

If you want, I can now expand each module page with extracted method signatures and short examples for the most important classes (for example `Game.cs`, `EntityBase`, `InventoryBase`, `ActionRuntime`).
