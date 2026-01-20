using UnityEngine;
using _Game.Systems;


namespace _Game
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class VisionConeVisualizer : MonoBehaviour
    {
        [SerializeField] 
        private NPCDetectionSystem _detectionSystem;

        [Header("Shape")] 
        [SerializeField] private int _segments = 64;
        [SerializeField] private float _coneHeight = 2.0f; // vertical thickness of the beam

        [Header("Offsets")] 
        [SerializeField] private Vector3 _meshLocalOffset = Vector3.zero;
        [SerializeField] private float _raycastHeight = 1.2f; // world-space eye height

        [Header("Options")] 
        [SerializeField] private bool _generateCaps = true; // NEW: top & bottom faces on/off

        [Header("Shader Sync")] 
        [SerializeField] private string _coneHeightProperty = "_ConeHeight";

        [SerializeField] private LayerMask _layerMask;
        
        private Mesh _mesh;
        private Renderer _renderer;
        private MaterialPropertyBlock _mpb;

        private Vector3[] _vertices;
        private Vector2[] _uvs;
        private int[] _triangles;

        void Awake()
        {
            _mesh = new Mesh { name = "VisionConeVolume" };
            GetComponent<MeshFilter>().mesh = _mesh;

            _renderer = GetComponent<Renderer>();
            _mpb = new MaterialPropertyBlock();
        }

        void LateUpdate()
        {
            if (_detectionSystem == null)
                return;

            BuildConeMesh();
            UpdateMaterialProperties();
        }

        private void UpdateMaterialProperties()
        {
            if (_renderer == null) return;

            _renderer.GetPropertyBlock(_mpb);
            _mpb.SetFloat(_coneHeightProperty, _coneHeight);
            _renderer.SetPropertyBlock(_mpb);
        }

        private void BuildConeMesh()
        {
            float radius = _detectionSystem.DetectionRadius;
            float halfFov = _detectionSystem.DetectionAngle * 0.5f;
           
            int ringVertCount = _segments + 1; // bottom ring + top ring
            int sideVertCount = ringVertCount * 2; // bottom & top
            int capVertCount = _generateCaps ? 2 : 0; // 2 centers (bottom + top)
            int vertexCount = sideVertCount + capVertCount;

            int sideQuadCount = _segments;
            int sideTriCount = sideQuadCount * 2; // 2 triangles per quad
            int sideIndexCount = sideTriCount * 3;

            int capTriCount = _generateCaps ? _segments * 2 : 0; // bottom + top
            int capIndexCount = capTriCount * 3;

            int indexCount = sideIndexCount + capIndexCount;

            if (_vertices == null || _vertices.Length != vertexCount)
            {
                _vertices = new Vector3[vertexCount];
                _uvs = new Vector2[vertexCount];
                _triangles = new int[indexCount];
            }

            Vector3 rayOrigin = transform.position + transform.up * _raycastHeight;

            // --- Build bottom & top rings ---
            for (int i = 0; i < ringVertCount; i++)
            {
                float t = (float)i / _segments;
                float angle = Mathf.Lerp(-halfFov, halfFov, t);

                // Local direction in XZ-plane
                Vector3 localDir = Quaternion.AngleAxis(angle, Vector3.up) * Vector3.forward;

                // World dir for raycast (NPC rotation)
                Vector3 worldDir = transform.TransformDirection(localDir);

                float distance = radius;
                if (Physics.Raycast(rayOrigin, worldDir, out RaycastHit hit, radius, _layerMask, QueryTriggerInteraction.Ignore))
                {
                    distance = hit.distance;
                }

                float normalizedDist = distance / radius;

                // Base local position offset from pivot
                Vector3 baseLocal = _meshLocalOffset + localDir * distance;

                // Bottom ring index
                int bottomIndex = i;
                // Top ring index
                int topIndex = i + ringVertCount;

                Vector3 bottom = baseLocal;
                bottom.y -= _coneHeight * 0.5f;

                Vector3 top = baseLocal;
                top.y += _coneHeight * 0.5f;

                _vertices[bottomIndex] = bottom;
                _vertices[topIndex] = top;

                // UVs: x = angle position, y = distance along beam (0..1)
                Vector2 uv = new Vector2(t, normalizedDist);
                _uvs[bottomIndex] = uv;
                _uvs[topIndex] = uv;
            }

            // --- If caps enabled, add center vertices for bottom & top ---
            int bottomCenterIndex = -1;
            int topCenterIndex = -1;

            if (_generateCaps)
            {
                bottomCenterIndex = sideVertCount;
                topCenterIndex = sideVertCount + 1;

                Vector3 centerBase = _meshLocalOffset;

                Vector3 bottomCenter = centerBase;
                bottomCenter.y -= _coneHeight * 0.5f;

                Vector3 topCenter = centerBase;
                topCenter.y += _coneHeight * 0.5f;

                _vertices[bottomCenterIndex] = bottomCenter;
                _vertices[topCenterIndex] = topCenter;

                // UVs for center – doesn't really matter too much,
                // but we can set distance=0 (y=0) and mid angle (x=0.5)
                _uvs[bottomCenterIndex] = new Vector2(0.5f, 0f);
                _uvs[topCenterIndex] = new Vector2(0.5f, 0f);
            }

            // --- Build side quads (walls) ---
            int ti = 0;
            for (int i = 0; i < _segments; i++)
            {
                int b0 = i;
                int b1 = i + 1;
                int t0 = i + ringVertCount;
                int t1 = i + 1 + ringVertCount;

                // First triangle
                _triangles[ti++] = b0;
                _triangles[ti++] = t0;
                _triangles[ti++] = t1;

                // Second triangle
                _triangles[ti++] = b0;
                _triangles[ti++] = t1;
                _triangles[ti++] = b1;
            }

            // --- Build caps (bottom & top) if enabled ---
            if (_generateCaps)
            {
                // Bottom cap (fan)
                for (int i = 0; i < _segments; i++)
                {
                    int i0 = i;
                    int i1 = i + 1;

                    // Order to face outward (depending on your handedness)
                    _triangles[ti++] = bottomCenterIndex;
                    _triangles[ti++] = i1;
                    _triangles[ti++] = i0;
                }

                // Top cap (fan)
                for (int i = 0; i < _segments; i++)
                {
                    int j0 = ringVertCount + i;
                    int j1 = ringVertCount + i + 1;

                    _triangles[ti++] = topCenterIndex;
                    _triangles[ti++] = j0;
                    _triangles[ti++] = j1;
                }
            }

            _mesh.Clear();
            _mesh.vertices = _vertices;
            _mesh.triangles = _triangles;
            _mesh.uv = _uvs;
            _mesh.RecalculateNormals();
        }
    }
}