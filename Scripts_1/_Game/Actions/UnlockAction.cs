using System;
using _Core;
using _Core.Actions;
using _Core.Entity;
using _Core.System;
using _Game.Entity;
using _Game.Systems;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Game.Actions
{
    [CreateAssetMenu(menuName = "Actions/ActionUnlock")]
    public class UnlockAction : ActionTemplate
    {
        public override string DisplayName => "Unlock";

        public override bool ActionCondition(EntityBase owner, EntityBase actor)
        {
            if (_isInteracted)
            {
                return false;
            }

            if (owner is DoubleDoorEntity door)
            {
                if (door.IsLocked)
                {
                    return true;
                }
            }

            return false;
        }

        public override void OnActionStart(EntityBase owner, EntityBase actor)
        {
            _isInteracted = true;
            DoubleDoorEntity door = owner as DoubleDoorEntity;
            if (door)
            {
                if (door.GetKeyItem() != null)
                {
                    PlayerInventory playerInventory = actor.GetSystem<EntityInventorySystem>() as PlayerInventory;
                    if (playerInventory && playerInventory.HasKeyItem(door.GetKeyItem(), door.ShouldDestroyKeyOnUse()))
                    {
                        door.Unlock();
                        UniTask.Delay(TimeSpan.FromSeconds(1f)).ContinueWith(() =>
                        {
                            door.Open();
                            OnActionEnd(owner, actor);
                        });
                        return;
                    }                   
                }
                else
                {
                    Debug.LogWarning("Door has no key item assigned for unlocking.", door);
                }
                door.Open();
            }
            UniTask.Delay(TimeSpan.FromSeconds(1f)).ContinueWith(() => { OnActionEnd(owner, actor); });
        }

        public override void OnActionEnd(EntityBase owner, EntityBase actor)
        {
            _isInteracted = false;
            actor.GetSystem<PlayerInteraction>().ResetInteraction();
        }

        public override Type GetActionType()
        {
            return typeof(UnlockAction);
        }
        
        public override UI_CursorType CursorType => UI_CursorType.Key;
    }
}