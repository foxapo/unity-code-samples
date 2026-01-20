using System;
using System.Collections.Generic;
using System.Linq;
using _Core.Actions;
using _Core.Entity;
using UnityEngine;

namespace _Core.System
{
    public class EntityInteractionSystem : EntitySystemBase
    {
        [SerializeField] private List<ActionTemplate> _actions = new();

        private readonly List<ActionRuntime> _actionsRuntime = new();

        public override Type GetProviderType()
        {
            return typeof(EntityInteractionSystem);
        }

        public override void SetOwner(EntityBase owner)
        {
            base.SetOwner(owner);
            _actionsRuntime.Clear();

            foreach (var template in _actions)
            {
                if (template != null)
                {
                    _actionsRuntime.Add(new ActionRuntime(template, owner));
                }
            }

            if (_actions.Count > 0)
            {
                owner.SetHasAction(true);
            }
        }

        public void AddAction(ActionTemplate template)
        {
            if (template == null || _actions.Contains(template)) return;
            _actions.Add(template);
        }

        protected override void OnEntityInitialized(EntityBase obj)
        {
        }

        public List<ActionRuntime> GetActions(EntityBase actor) => _actionsRuntime.Where(a => a.ActionCondition(actor)).ToList();

        public bool TryGetActions(EntityBase actor, out List<ActionRuntime> actions)
        {
            actions = GetActions(actor);
            return actions.Count > 0;
        }

        public void ClearActions()
        {
            _actions.Clear();
            _actionsRuntime.Clear();
        }
    }
}