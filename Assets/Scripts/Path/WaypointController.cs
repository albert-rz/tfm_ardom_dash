using UnityEngine;

namespace ARdomDash
{
    public class WaypointController : MonoBehaviour
    {
        [Tooltip("Waypoint will switch to this color when detected")]
        [SerializeField]
        private Color _detectionColor;

        // Private fields
        private Renderer _renderer;

        void Start()
        {
            _renderer = GetComponent<Renderer>();
            _renderer.material.color = Color.white;
        }

        void Update()
        {
            
        }

        void OnTriggerEnter(Collider other)
        {
            _renderer.material.color = _detectionColor;
        }

        public void OnTriggerExit(Collider other)
        {

            _renderer.material.color = Color.white;
            Destroy(gameObject);
        }
    }
}