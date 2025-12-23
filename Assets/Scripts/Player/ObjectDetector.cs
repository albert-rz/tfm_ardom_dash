using System;
using UnityEngine;

namespace ARdomDash
{
    public class ObjectDetector : MonoBehaviour
    {
        private string _detectionTag;
        private Action<Vector3> _paramAction = null;
        private Action _action = null;

        public void Init(string detectionTag, Action<Vector3> action)
        {
            _detectionTag = detectionTag;

            _paramAction = action;
        }

        public void Init(string detectionTag, Action action)
        {
            _detectionTag = detectionTag;

            _action = action;
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(_detectionTag))
            {
                // The following code is safe enough since only one of the actions will be set
                _paramAction?.Invoke(other.gameObject.transform.position);
                _action?.Invoke();
            }
        }

        // void OnTriggerExit(Collider other)
        // {
        //     if (other.CompareTag(_detectionTag))
        //     {
        //         // Delete waypoint
        //         Destroy(other.gameObject);
        //     }
        // }
    }
}
