using AI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AI.DebugGoap
{
    /// <summary>
    /// Click on agents in the scene to select them for the GOAP debug overlay.
    /// Attach to a persistent GameObject (e.g. Main Camera or a dedicated Debug object).
    /// </summary>
    public class GoapAgentSelector : MonoBehaviour
    {
        public static GoapAgent SelectedAgent { get; private set; }

        [SerializeField] private LayerMask agentLayerMask = ~0;

        private Camera _camera;

        private void Awake()
        {
            _camera = Camera.main;
        }

        private void Update()
        {
            if (!Mouse.current.leftButton.wasPressedThisFrame) return;
            if (_camera == null) _camera = Camera.main;
            if (_camera == null) return;

            var worldPos = _camera.ScreenToWorldPoint(Input.mousePosition);
            var hit = Physics2D.OverlapPoint(worldPos, agentLayerMask);

            if (hit != null)
            {
                var agent = hit.GetComponent<GoapAgent>();
                if (agent == null) agent = hit.GetComponentInParent<GoapAgent>();

                if (agent != null)
                {
                    SelectedAgent = agent;
                    return;
                }
            }

            // Fallback: raycast for 3D colliders
            var ray = _camera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out var hit3D, 100f, agentLayerMask))
            {
                var agent = hit3D.collider.GetComponent<GoapAgent>();
                if (agent == null) agent = hit3D.collider.GetComponentInParent<GoapAgent>();

                if (agent != null)
                    SelectedAgent = agent;
            }
        }

        /// <summary>
        /// Programmatically set the selected agent (e.g. from editor scripts).
        /// </summary>
        public static void Select(GoapAgent agent)
        {
            SelectedAgent = agent;
        }

        public static void Deselect()
        {
            SelectedAgent = null;
        }
    }
}
