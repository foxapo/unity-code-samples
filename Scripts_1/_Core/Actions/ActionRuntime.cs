using _Core.Entity;
using UnityEngine;

namespace _Core.Actions
{
    public class ActionRuntime
    {
        public EntityBase Owner { get; }
        public ActionTemplate Template { get; }
        public string DisplayName => Template.DisplayName;
        public UI_CursorType CursorType => Template.CursorType;

        public ActionRuntime(ActionTemplate template, EntityBase owner)
        {
            // Create new scriptable instance of the action template for this runtime
            Template = (ActionTemplate)ScriptableObject.CreateInstance(template.GetActionType());
            // Template = template;
            Owner = owner;
        }

        public bool ActionCondition(EntityBase actor)
        {
            return Template.ActionCondition(Owner, actor);
        }

        public void StartInteraction(EntityBase actor)
        {
            // Debug.Log($"StartInteraction::{DisplayName}");
            Template.OnActionStart(Owner, actor);
        }

        public void EndInteraction(EntityBase actor)
        {
            // Debug.Log($"EndInteraction::{DisplayName}");
            Template.OnActionEnd(Owner, actor);
        }
    }
}