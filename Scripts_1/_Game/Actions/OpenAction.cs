using System;
using _Core;
using _Core.Actions;
using _Core.Entity;
using _Game.Entity;
using _Game.Systems;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Game.Actions
{
    [CreateAssetMenu(menuName = "Actions/ActionOpen")]
    public class OpenAction : ActionTemplate
    {
        public override string DisplayName => "Open";

        public override bool ActionCondition(EntityBase owner, EntityBase actor)
        {
            if (_isInteracted)
            {
                return false;
            }
            
            if (owner is DoubleDoorEntity door)
            {
                if (!door.IsOpen && !door.IsLocked)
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
            return typeof(OpenAction);
        }
        
        public override UI_CursorType CursorType => UI_CursorType.Grab;
    }
}