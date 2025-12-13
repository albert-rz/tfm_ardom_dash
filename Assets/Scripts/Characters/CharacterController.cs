using System;
using UnityEngine;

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

        // Events
        public static event Action OnCellPassed;
        
        // Private fields
        private CharacterState _prevState = CharacterState.Idle;
        private SessionState _prevSessionState = SessionState.Init;

        private Animator _animator;
        private GameObject _joker;

        private float _rotationSpeed = 720f; // degrees per second
        private bool _isRotating = false;
        private Quaternion _targetRotation;

        private Vector3 _targetPosition;
        private GameObject _currentCell;

        private float _speed = 0.2f;

        public void OnEnable()
        {
            // Init events
            SwipeDetector.OnJump += Jump;
            SwipeDetector.OnTurnRight += TurnRight;
            SwipeDetector.OnTurnLeft += TurnLeft;
            SwipeDetector.OnRoll += Roll;
        }

        public void Awake()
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
            ClearAllTriggers();
        }

        // Update is called once per frame
        void Update()
        {
            UpdateStateFrom(_session.state);
            UpdateAnimator();

            if (_isRotating)
            {
                Debug.Log($"lkasdjflkasdjflksjdfkl;sdjflksjdflk;jasdklf {_rotationSpeed * Time.deltaTime} {_rotationSpeed} {Time.deltaTime}");
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    _targetRotation,
                    _rotationSpeed * Time.deltaTime
                    // 7f
                );

                // Stop when close enough
                if (Quaternion.Angle(transform.rotation, _targetRotation) < 0.1f)
                {
                    transform.rotation = _targetRotation;
                    _isRotating = false;
                }
            }

            if (_character.state == CharacterState.Running || _character.state == CharacterState.Jumping)
            {
                if (_targetPosition != null)
                {
                    transform.position = Vector3.MoveTowards(
                        transform.position,
                        _targetPosition,
                        _speed * Time.deltaTime
                    );
                }
            }

            // Debug.Log($"{_character.state} {transform.position} {_targetPosition}");
        }

        public void OnApplicationQuit()
        {
            _character.state = CharacterState.Idle;
        }

        private void UpdateStateFrom(SessionState state)
        {
            if (state == _prevSessionState)
            {
                return;
            }

            _prevSessionState = state;

            switch (state)
            {
                case SessionState.Scanning:
                    _character.state = CharacterState.Idle;
                    break;
                case SessionState.InitCountdown:
                case SessionState.Countdown:
                    _character.state = CharacterState.Ready;
                    break;
                case SessionState.InitPlaying:
                case SessionState.Playing:
                    _character.state = CharacterState.Running;
                    break;
                default:
                    Debug.LogError("Unknown session state");
                    break;
            }
        }

        private void UpdateAnimator()
        {
            if (_character.state  == _prevState)
            {
                return;
            }

            _prevState = _character.state ;

            Debug.Log($"Updating animator to state: {_character.state }");

            // ClearAllTriggers();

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

        void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.layer == Layers.WAYPOINT_STRAIGHT)
            {
                Debug.Log($"New waypoint - layer: {other.gameObject.layer} pos: {other.transform.position} character pos: {transform.position}");
                _targetPosition = other.transform.position;
            }
            else if (other.gameObject.layer == Layers.GROUND)
            {
                // Debug.Log($"Character is in new cell: {other.gameObject.transform.position}");
            }
            else
            {
                Debug.Log($"Collision with {other.gameObject.layer}");
            }
        }

        void OnTriggerExit(Collider other)
        {
            if (other.gameObject.layer == Layers.GROUND)
            {
                if (other.gameObject.transform.position != _currentCell.transform.position)
                {
                    // Debug.Log($"Exiting cell in {other.transform.position}");
                    Debug.Log($"Passed cell in pos: {other.gameObject.transform.position} current pos: {_currentCell.transform.position} cell to delete");
                    OnCellPassed?.Invoke();
                }
            }
        }

        void OnCollisionEnter(Collision collision)
        {
            if (collision.collider.gameObject.layer == Layers.WALL)
            {
                Debug.Log("Character hit wall");
            }
            else if (collision.collider.gameObject.layer == Layers.GROUND)
            {
                Debug.Log($"Character is in new cell: {collision.collider.gameObject.transform.position}");
                _currentCell = collision.collider.gameObject;
            }
        }
    }
}

