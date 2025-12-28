using UnityEngine;

namespace ARdomDash
{
    public class MicheleAnimations : MonoBehaviour
    {
        // [SerializeField]
        // [Tooltip("Reference to parent object with character controller")]
        private PlayerController _controller;

        void Start()
        {
            _controller = gameObject.GetComponentInParent<PlayerController>();

            if (_controller == null)
            {
                Debug.LogError("Animator was not passed the reference to the controller it belongs to");
            }
        }

        public void OnDieForwardEnded()
        {
            Debug.Log("Dying forward animation ended!");
            _controller.OnDieForwardEnded();
        }

        public void OnJumpEnded()
        {
            Debug.Log("Jump animation ended!");
            _controller.OnJumpEnded();
        }

        public void OnRollEnded()
        {
            Debug.Log("Roll animation ended!");
            _controller.OnRollEnded();
        }

        public void OnDrown()
        {
            Debug.Log("Drown animation ended");
            _controller.OnDrown();
        }
    }
}
