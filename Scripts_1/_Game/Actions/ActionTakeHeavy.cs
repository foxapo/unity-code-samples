using System;
using _Core;
using _Core.Actions;
using _Core.Entity;
using _Core.System;
using _Game.Entity;
using _Game.Systems;
using DG.Tweening;
using UnityEngine;

namespace _Game.Actions
{
    [CreateAssetMenu(fileName = "ActionTakeHeavy", menuName = "Actions/ActionTakeHeavy")]
    public class ActionTakeHeavy : ActionTemplate
    {
        public override string DisplayName => "Take in hands";

        public override bool ActionCondition(EntityBase owner, EntityBase actor)
        {
            if (_isInteracted)
                return false;

            if (actor is PlayerEntityBase player)
            {
                // TODO: Notify the player
                return !player.HasItemInHands();
            }
            else
            {
                return false;
            }
        }

        public override void OnActionStart(EntityBase owner, EntityBase actor)
        {
            _isInteracted = true;
            actor.GetSystem<PlayerInteraction>().ResetInteraction();
            if (owner is ItemEntity item)
            {
                var inventoryItem = item.GetInventoryItem();
                if (inventoryItem != null)
                {
                    var actorInventory = actor.GetSystem<EntityInventorySystem>();
                    if (actorInventory.TakeItemToHands((ItemEntity)owner))
                    {
                        OnActionEnd(owner, actor);
                    }
                }
            }
        }

        public override void OnActionEnd(EntityBase owner, EntityBase actor)
        {
            owner.transform.DOScale(owner.transform.localScale * 1.2f, 0.2f).SetLoops(2, LoopType.Yoyo).SetEase(Ease.InOutSine).OnComplete(() =>
            {
                Debug.Log("ActionTake::OnActionEnd - Taking item from " + owner.name);
                actor.GetSystem<PlayerInteraction>().ResetInteraction();
                actor.GetSystem<EntityInventorySystem>().AttachEntity(owner, InventorySlot.Hands);
                _isInteracted = false;
            });
        }

        public override Type GetActionType()
        {
            return typeof(ActionTakeHeavy);
        }

        public override UI_CursorType CursorType => UI_CursorType.Grab;
    }
}