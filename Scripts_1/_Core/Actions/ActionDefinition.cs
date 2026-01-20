using System;
using _Core.Entity;
using UnityEngine;

namespace _Core.Actions
{
    public abstract class ActionTemplate : ScriptableObject
    {
        protected bool _isInteracted = false;
        public abstract string DisplayName { get; }
        public abstract bool ActionCondition(EntityBase owner, EntityBase actor);
        public abstract void OnActionStart(EntityBase owner, EntityBase actor);
        public abstract void OnActionEnd(EntityBase owner, EntityBase actor);
        public abstract Type GetActionType();
        public abstract UI_CursorType CursorType { get; }
    }
}