using System;
using _Core.Entity;
using _Core.System;
using _Game.Entity;
using UnityEngine;

namespace _Game.Systems
{
    public class RobotEyeSystem : EntitySystemBase
    {
        [SerializeField] private Renderer _eyeRenderer;
        [SerializeField] private Color _calmColor = Color.green;
        [SerializeField] private Color _alertedColor = Color.yellow;
        [SerializeField] private Color _aggressiveColor = Color.red;

        private MaterialPropertyBlock _mpb;

        public override Type GetProviderType()
        {
            return typeof(RobotEyeSystem);
        }

        protected override void OnEntityInitialized(EntityBase obj)
        {
            if (obj is RobotEntity robot)
            {
                // Debug.Log("RobotEyeSystem initialized for RobotEntity");
                robot.GetSystem<NPCDetectionSystem>().StatusChanged += OnRobotStatusChanged;
                _mpb = new MaterialPropertyBlock();
                OnRobotStatusChanged(RobotStatus.Calm);
            }
        }

        private void OnRobotStatusChanged(RobotStatus status)
        {
            Color baseColor, emissiveColor;
            // Debug.Log($"RobotEyeSystem changing eye color to {status}");
            switch (status)
            {
                case RobotStatus.Calm:
                    // Handle calm state
                    baseColor = _calmColor;
                    emissiveColor = _calmColor;
                    break;
                case RobotStatus.Alerted:
                    // Handle alerted state
                    baseColor = _alertedColor;
                    emissiveColor = _alertedColor;
                    break;
                case RobotStatus.Aggressive:
                    // Handle aggressive state
                    baseColor = _aggressiveColor;
                    emissiveColor = _aggressiveColor;
                    break;
                default:
                    return;
            }

            _eyeRenderer.GetPropertyBlock(_mpb);
            _mpb.SetColor("_BaseColor", baseColor);
            _mpb.SetColor("_Color", baseColor);
            _mpb.SetColor("_EmissionColor", emissiveColor);
            _eyeRenderer.SetPropertyBlock(_mpb);
        }
    }
}