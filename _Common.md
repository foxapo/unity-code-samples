Common Module — Overview

Responsibilities
- Shared utilities, singleton base classes, type registry, and event dispatcher used across Core and Game modules.

Key files to inspect
- Assets/Scripts/_Common/MonoBehaviourSingleton.cs — pattern used for manager classes
- Assets/Scripts/_Common/EventDispatcher.cs — lightweight event bus and subscription model
- Assets/Scripts/_Common/TypeRegistry.cs — runtime type mapping (used for reflection-based creation)
- Assets/Scripts/_Common/Extensions.cs — helper methods and extensions used throughout the project

Extraction checklist
- Document the singleton lifecycle expectations (when Instance is available).
- Document EventDispatcher API: how to subscribe/unsubscribe and threading assumptions.
- List important extension methods and typical usage sites.

Notes
- EventDispatcher thread-safety: assume main-thread only; document if any off-main-thread uses exist.
- TypeRegistry is an important extension point for runtime-type lookup — document how new types are registered.
