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

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        public void Start()
        {
            _renderer = GetComponent<Renderer>();
            _renderer.material.color = Color.white;
        }

        // Update is called once per frame
        public void Update()
        {
            
        }

        public void OnTriggerEnter(Collider other)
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