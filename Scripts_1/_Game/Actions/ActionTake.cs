using System;
using _Core;
using _Core.Actions;
using _Core.Entity;
using _Core.System;
using _Game.Entity;
using _Game.Systems;
using DG.Tweening;
using UnityEngine;
using Object = UnityEngine.Object;

namespace _Game.Actions
{
    [CreateAssetMenu(menuName = "Actions/ActionTake")]
    public class ActionTake : ActionTemplate
    {
        public override string DisplayName => "Take";

        private bool _isSuccess = false;

        public override bool ActionCondition(EntityBase owner, EntityBase actor)
        {
            return !_isInteracted;
        }

        public override void OnActionStart(EntityBase owner, EntityBase actor)
        {
            // Debug.Log("ActionTake::OnActionStart - Taking item from " + owner.name + " by " + actor.name);
            _isInteracted = true;

            if (actor is PlayerEntityBase player)
            {
                if (player.HasItemInHands())
                {
                    _isInteracted = false;
                    // TODO: Notify the player
                    // Debug.LogWarning("ActionTake::OnActionStart - Player already has item in hands!");
                    actor.GetSystem<PlayerInteraction>().ResetInteraction();
                    return;
                }
            }

            actor.GetSystem<PlayerInteraction>().ResetInteraction();
            if (owner is ItemEntity item)
            {
                var inventoryItem = item.GetInventoryItem();
                if (inventoryItem != null)
                {
                    var actorInventory = actor.GetSystem<EntityInventorySystem>();
                    _isSuccess = actorInventory.TakeItemToInventory(inventoryItem);
                }
            }

            OnActionEnd(owner, actor);
        }

        public override void OnActionEnd(EntityBase owner, EntityBase actor)
        {
            owner.transform.DOScale(owner.transform.localScale * 1.2f, 0.2f).SetLoops(2, LoopType.Yoyo).SetEase(Ease.InOutSine).OnComplete(() =>
            {
                // Debug.Log("ActionTake::OnActionEnd - Taking item from " + owner.name);
                actor.GetSystem<PlayerInteraction>().ResetInteraction();
                _isInteracted = false;
                if (_isSuccess)
                    Object.DestroyImmediate(owner.gameObject);
            });
        }

        public override Type GetActionType()
        {
            return typeof(ActionTake);
        }

        public override UI_CursorType CursorType => UI_CursorType.Grab;
    }
}