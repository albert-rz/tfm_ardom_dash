using UnityEngine;

namespace ARdomDash
{   
    public class FPSDetector : MonoBehaviour
    {
        // Scriptable objects
        private SessionSettings _session;

        //Other

        private float _timer = 0f;

        void Awake()
        {
            _session = Utils.LoadSession();
        }

        void Start()
        {

        }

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
