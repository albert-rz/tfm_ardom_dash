using UnityEngine;

namespace ARdomDash
{
    public class MicheleAnimations : MonoBehaviour
    {
        // [SerializeField]
        // [Tooltip("Reference to parent object with character controller")]
        private ARdomDashCharacterController _character;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _character = gameObject.GetComponentInParent<ARdomDashCharacterController>();

            if (_character == null)
            {
                Debug.LogError("Animator was not passed the reference to the controller it belongs to");
            }
        }

        // Update is called once per frame
        void Update()
        {

        }

        public void OnJumpEnded()
        {
            Debug.Log("Jump animation ended!");
            _character.OnJumpEnded();
        }

        public void OnRollEnded()
        {
            Debug.Log("Roll animation ended!");
            _character.OnRollEnded();
        }

        public void OnDrown()
        {
            Debug.Log("Drown animation ended");
            _character.OnDrown();
        }
    }
}
