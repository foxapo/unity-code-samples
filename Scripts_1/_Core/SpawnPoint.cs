using System;
using UnityEngine;

namespace _Core
{
    public class SpawnPoint : MonoBehaviour
    {
        private void Start()
        {
            // Disable renderers on root and children
            var rootRenderer = GetComponent<Renderer>();
            if (rootRenderer != null)
            {
                rootRenderer.enabled = false;
            }
            var renderers = GetComponentsInChildren<Renderer>();
            foreach (var renderer in renderers)
            {
                renderer.enabled = false;
            }
        }
    }
}