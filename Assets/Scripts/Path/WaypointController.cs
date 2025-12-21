using UnityEngine;

namespace ARdomDash
{
    public class WaypointController : MonoBehaviour
    {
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
            if (other.gameObject.layer == Layers.CHARACTER_BACK_DETECTOR)
            {
                _renderer.material.color = Color.red;
            }
            else
            {
                _renderer.material.color = Color.green;
            }
            
        }

        public void OnTriggerExit(Collider other)
        {
            if (other.gameObject.layer == Layers.CHARACTER_BACK_DETECTOR)
            {
                _renderer.material.color = Color.yellow;
                // Destroy(transform.parent.gameObject, 0.5f);
            }
            else
            {
                _renderer.material.color = Color.white;
            }
        }
    }
}