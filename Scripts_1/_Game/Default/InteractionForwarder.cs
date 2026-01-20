using _Core.Entity;
using UnityEngine;

namespace _Game
{
    public class InteractionForwarder : UnityEngine.MonoBehaviour
    {
        [SerializeField] private EntityBase _entity;

        public EntityBase GetEntity() => _entity;
    }
}