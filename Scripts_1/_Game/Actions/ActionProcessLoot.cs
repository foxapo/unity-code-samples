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
    [CreateAssetMenu(menuName = "Actions/ActionProcessLoot")]
    public class ActionProcessLoot : ActionTemplate
    {
        public override string DisplayName => "Process Loot";

        private bool _isSuccess = false;

        public override bool ActionCondition(EntityBase owner, EntityBase actor)
        {
            return !_isInteracted;
        }

        public override void OnActionStart(EntityBase owner, EntityBase actor)
        {
            _isInteracted = true;
            
            if (owner is LootStationEntity lootStation)
            {
                _isSuccess = lootStation.ProcessLoot(actor);
            }

            UniTask.Delay(TimeSpan.FromSeconds(3f)).ContinueWith(() => { OnActionEnd(owner, actor); });
        }

        public override void OnActionEnd(EntityBase owner, EntityBase actor)
        {
            Debug.Log("ActionProcessLoot::OnActionEnd - Processing loot from " + owner.name);
            _isInteracted = false;
            if (owner is LootStationEntity lootStation)
            {
                if (_isSuccess)
                    lootStation.CloseLids();
            }
            actor.GetSystem<PlayerInteraction>().ResetInteraction();
        }

        public override Type GetActionType()
        {
            return typeof(ActionProcessLoot);
        }

        public override UI_CursorType CursorType => UI_CursorType.Money;
    }
}