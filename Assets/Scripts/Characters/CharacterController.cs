using UnityEngine;
using UnityEngine.InputSystem;

namespace ARdomDash
{
    public class ARdomDashCharacterController : MonoBehaviour
    {
        // Serialized fields
        [Header("Subscriptable Objects")]
        [Tooltip("Reference to session settings")]
        [SerializeField]
        private SessionSettings _session;

        [Tooltip("Reference to character settings")]
        [SerializeField]
        private CharacterSettings _character;

        private CharacterState _prevState = CharacterState.Idle;
        private SessionState _prevSessionState;

        private Animator _animator;
        private GameObject _joker;

        private void Awake()
        {
            _animator = GetComponentInChildren<Animator>();
            if (_animator == null)
            {
                Debug.LogError("Animator component not found");
            }

            _joker = transform.GetChild(0).gameObject;
            
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            UpdateStateFrom(_session.state);
            UpdateAnimator();

            // _joker.transform.position = new Vector3(_joker.transform.position.x, 0f, _joker.transform.position.z);
            // _joker.transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0);
            // Debug.Log(_joker.transform.rotation);

            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                Debug.Log("SPACE PRESSED!");
                Jump();
            }
        }

        private void UpdateStateFrom(SessionState state)
        {
            if (_session.state  == _prevSessionState)
            {
                return;
            }

            Debug.Log($"Prev session state: {_prevSessionState} new session state: {_session.state}");
            _prevSessionState = _session.state ;

            switch (state)
            {
                case SessionState.Scanning:
                    _character.state = CharacterState.Idle;
                    break;
                case SessionState.Countdown:
                    _character.state = CharacterState.Ready;
                    break;
                case SessionState.Playing:
                    _character.state = CharacterState.Running;
                    break;
                default:
                    Debug.LogWarning("Unknown session state");
                    break;
            }
        }

        private void UpdateAnimator()
        {
            if (_animator == null)
            {
                Debug.LogError("Animator component is missing");
                return;
            }

            if (_character.state  == _prevState)
            {
                return;
            }

            _prevState = _character.state ;
            // _joker.transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0);

            Debug.Log($"Updating animator to state: {_character.state }");

            switch (_character.state )
            {
                case CharacterState.Idle:
                    break;
                case CharacterState.Ready:
                    _animator.SetTrigger("to_ready");
                    break;
                case CharacterState.Running:
                    _animator.SetBool("running", true);
                    break;
                case CharacterState.Jumping:
                    _animator.SetTrigger("jump");
                    break;
                case CharacterState.Falling:
                    break;
                default:
                    Debug.LogWarning("Unknown character state");
                    break;
            }
        }

        public void Jump()
        {
            Debug.Log("Jump!");
            _character.state = CharacterState.Jumping;
            // _animator.SetTrigger("jump");
            // Invoke("DoJump", 0.2f);
        }

        // private void DoJump()
        // {
        //     GetComponent<Rigidbody>().AddForce(Vector3.up * 1.1f, ForceMode.Acceleration);
        // }

        public void OnJumpEnded()
        {
            Debug.Log("Jump ended!");
            _character.state = CharacterState.Running;
        }
    }
}

