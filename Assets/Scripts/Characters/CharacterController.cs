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

        public float _rotationSpeed = 0f; // degrees per second
        private bool _isRotating = false;
        private Quaternion _targetRotation;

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
            HandleKeyboardInputs();

            if (_isRotating)
            {
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    _targetRotation,
                    // _rotationSpeed * Time.deltaTime
                    5f
                );

                // Stop when close enough
                if (Quaternion.Angle(transform.rotation, _targetRotation) < 0.1f)
                {
                    transform.rotation = _targetRotation;
                    _isRotating = false;
                }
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

            Debug.Log($"Updating animator to state: {_character.state }");

            ClearAllTriggers();

            switch (_character.state )
            {
                case CharacterState.Idle:
                    break;
                case CharacterState.Ready:
                    _animator.SetTrigger("ready");
                    break;
                case CharacterState.Running:
                    _animator.SetBool("running", true);
                    break;
                case CharacterState.Jumping:
                    _animator.SetTrigger("jump");
                    break;
                case CharacterState.Rolling:
                    _animator.SetTrigger("roll");
                    break;
                case CharacterState.Falling:
                    break;
                default:
                    Debug.LogWarning("Unknown character state");
                    break;
            }

            if (_character.state != CharacterState.Idle)
            {
                _joker.transform.localPosition = Vector3.zero;
                _joker.transform.localRotation = Quaternion.identity;
            }
        }

        public void HandleKeyboardInputs()
        {
            if (Keyboard.current.iKey.wasPressedThisFrame)
            {
                Jump();
            }
            else if (Keyboard.current.kKey.wasPressedThisFrame)
            {
                Roll();
            }
            else if (Keyboard.current.lKey.wasPressedThisFrame)
            {
                TurnRight();
            }
            else if (Keyboard.current.jKey.wasPressedThisFrame)
            {
                TurnLeft();
            }
        }

        public void Jump()
        {
            Debug.Log("Jump!");
            _character.state = CharacterState.Jumping;
        }

        public void OnJumpEnded()
        {
            Debug.Log("Jump ended!");
            _character.state = CharacterState.Running;
        }

        public void Roll()
        {
            Debug.Log("Rolling");
            _character.state = CharacterState.Rolling;
        }

        public void OnRollEnded()
        {
            Debug.Log("Roll ended");
            _character.state = CharacterState.Running;
        }

        public void TurnRight()
        {
            Debug.Log("Turning right");
            
            if (_isRotating)
            {
                Debug.Log("Already rotating, ignoring turn command");
                return;
            }

            _targetRotation = transform.rotation * Quaternion.Euler(0, 90, 0);
            _isRotating = true;
        }

        public void TurnLeft()
        {
            Debug.Log("Turning left");
            
            if (_isRotating)
            {
                Debug.Log("Already rotating, ignoring turn command");
                return;
            }

            _targetRotation = transform.rotation * Quaternion.Euler(0, -90, 0);
            _isRotating = true;
        }

        private void ClearAllTriggers()
        {
            foreach (AnimatorControllerParameter param in _animator.parameters)
            {
                if (param.type == AnimatorControllerParameterType.Trigger)
                {
                    _animator.ResetTrigger(param.name);
                }
            }
        }
    }
}

