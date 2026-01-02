using System;
using UnityEngine;

namespace ARdomDash
{
    public class WaypointDetector : MonoBehaviour
    {
        private string _detectionTag;
        private Color _detectionColor;
        private Action<Vector3> _paramAction = null;
        private Action _action = null;

        public void Init(string detectionTag, Action<Vector3> action, Color detectionColor = default)
        {
            _detectionTag = detectionTag;
            _detectionColor = detectionColor;

            _paramAction = action;
        }

        public void Init(string detectionTag, Action action, Color detectionColor = default)
        {
            _detectionTag = detectionTag;
            _detectionColor = detectionColor;

            _action = action;
        }

        void OnTriggerEnter(Collider other)
        {
            if (string.IsNullOrWhiteSpace(_detectionTag))
            {
                return;
            }

            if (other.CompareTag(_detectionTag))
            {
                other.gameObject.GetComponent<Renderer>().material.color = _detectionColor;

                // The following code is safe enough since only one of the actions will be set
                _paramAction?.Invoke(other.gameObject.transform.position);
                _action?.Invoke();
            }
        }

        void OnTriggerExit(Collider other)
        {
            if (string.IsNullOrWhiteSpace(_detectionTag))
            {
                return;
            }

            if (other.CompareTag(_detectionTag))
            {
                // Delete waypoint
                Destroy(other.gameObject);
            }
        }
    }
}
