using System;
using _Core.Entity;

namespace _Common.Interfaces
{
    public interface IProvider
    {
        Type GetProviderType();

        void OnTick(float deltaTime);
        void SetOwner(EntityBase owner);
    }

    public interface IUISystem : IProvider
    {
        // This interface can be extended with UI-specific methods if needed.
        void OnGameIsNotRunning();
        void OnGameIsRunning();
    }

    public interface IGameSystem : IProvider
    {
    }

    public interface IEntitySystem : IProvider
    {
    }

    public interface IPlayerSystem : IEntitySystem
    {
    }
}