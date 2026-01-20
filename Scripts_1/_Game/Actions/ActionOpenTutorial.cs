using System;
using _Common;
using _Core;
using _Core.Actions;
using _Core.Entity;
using _Game.Systems;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Game.Actions
{
    [CreateAssetMenu(menuName = "Actions/ActionOpenTutorial")]
    public class ActionOpenTutorial : ActionTemplate
    {
        public override string DisplayName => "Open Tutorial";

        public override bool ActionCondition(EntityBase owner, EntityBase actor)
        {
            return !_isInteracted;
        }

        public override void OnActionStart(EntityBase owner, EntityBase actor)
        {
            _isInteracted = true;
            EventDispatcher.DispatchEvent(Events.UI.RequestTutorialOpen);
            UniTask.Delay(TimeSpan.FromSeconds(1f)).ContinueWith(() => { OnActionEnd(owner, actor); });
        }

        public override void OnActionEnd(EntityBase owner, EntityBase actor)
        {
            _isInteracted = false;
            actor.GetSystem<PlayerInteraction>().ResetInteraction();
        }

        public override Type GetActionType()
        {
            return typeof(ActionOpenTutorial);
        }

        public override UI_CursorType CursorType => UI_CursorType.Clue;
    }
}