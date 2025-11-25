using UnityEngine;

namespace ARdomDash
{   
    public class FPSDetector : MonoBehaviour
    {
        // Serialized fields
        [Header("Subscriptable Objects")]
        [Tooltip("Reference to session settings")]
        [SerializeField]
        private SessionSettings _session;

        private float _timer = 0f;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (_session == null)
            {
                Debug.LogError("SessionSettings reference is missing in FPSDetector");
            }
        }

        // Update is called once per frame
        void Update()
        {
            _session.fps = 1.0f / Time.deltaTime;

            _timer += Time.deltaTime;

            if (_timer >= 0.1f)   // update 10 times per second
            {
                _session.fps = 1.0f / Time.deltaTime;
            }
        }
    }
}
