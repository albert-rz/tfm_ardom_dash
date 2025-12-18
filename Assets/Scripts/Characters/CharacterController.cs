using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TextCore.Text;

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
            // var foo = 0.05f;
            // var bar = new Vector3(0f, 0.01f, 0f);
            // _character.grounded = Physics.Raycast(transform.position + foo, Vector3.down + bar, foo, Layers.GROUND);

            UpdateStateFrom(_session.state);
            UpdateGrounded();
            UpdateAnimator();

            if (_character.state != CharacterState.Running && _character.state != CharacterState.Jumping)
            {
                // Do nothing
                return;
            }

            if (_isRotating)
            {
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    _targetRotation,
                    _rotationSpeed * Time.deltaTime
                );

                // Stop when close enough
                if (Quaternion.Angle(transform.rotation, _targetRotation) < 0.1f)
                {
                    transform.rotation = _targetRotation;
                    _isRotating = false;
                }
            }

            if (!_character.grounded)
            {
                _character.state = CharacterState.Falling;
            }

            if (_targetPosition != null)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    _targetPosition,
                    _speed * Time.deltaTime
                );
            }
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
                    _animator.SetTrigger("falling");
                    break;
                case CharacterState.Dead:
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

        private void UpdateGrounded()
        {
            var origin = transform.position + new Vector3(0f, 0.05f, 0f);
            var direction = Vector3.down;
            var distance = 0.1f;

            LayerMask mask = LayerMask.GetMask("Ground");
            _character.grounded = Physics.Raycast(origin, direction, distance, mask);
            
            if (_character.grounded)
            {
                Debug.DrawRay(origin, Vector3.down * distance, Color.green);
            }
            else
            {
                Debug.DrawRay(origin, Vector3.down * distance, Color.red);
            }
        }

        public void Jump()
        {
            if (_character.state != CharacterState.Running)
            {
                Debug.Log($"Skip jump because character is not running - state: {_character.state}");
                return;
            }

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
            if (_character.state != CharacterState.Running)
            {
                Debug.Log($"Skip roll because character is not running - state: {_character.state}");
                return;
            }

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
            if (_character.state != CharacterState.Running)
            {
                Debug.Log($"Skip turn right because character is not running - state: {_character.state}");
                return;
            }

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
            if (_character.state != CharacterState.Running)
            {
                Debug.Log($"Skip turn left because character is not running - state: {_character.state}");
                return;
            }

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
                Debug.Log($"New waypoint - layer: {other.gameObject.layer} pos: {other.transform.position}");
                _targetPosition = other.transform.position;
            }
            else if (other.gameObject.layer == Layers.GROUND)
            {
                Debug.Log($"Character is in new cell: {other.gameObject.transform.position}");
            }
            else if (other.gameObject.layer == Layers.POOL_BASE)
            {
                // Nothing
            }
            else
            {
                Debug.Log($"Trigger collision with {other.gameObject.layer}");
            }
        }

        void OnTriggerExit(Collider other)
        {
            if (other.gameObject.layer == Layers.GROUND)
            {
                if (other.gameObject.transform.position != _currentCell.transform.position)
                {
                    Debug.Log($"Passed cell in pos: {other.gameObject.transform.position}");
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
            else if (collision.collider.gameObject.layer == Layers.POOL_BASE)
            {
                Debug.Log("Character is at the bottom of the pool");
                _character.state = CharacterState.Dead;
            }
            else if (collision.collider.gameObject.layer == Layers.BARRIER)
            {
                Debug.Log($"Collision with barrier: {collision.collider.gameObject.name} parent: {collision.collider.gameObject.transform.parent}");
            }
            else
            {
                Debug.Log($"Collision with {collision.collider.gameObject.layer}");
            }
        }

        public void OnCollisionExit(Collision collision)
        {
            if (collision.collider.gameObject.layer == Layers.GROUND)
            {
                // _character.state = CharacterState.Falling;

                // Debug.Log($"Character lost contact with ground cell, checking raycast - isGrounded: {_isGrounded}");

                // if (!_isGrounded)
                // {
                //     _character.state = CharacterState.Falling;
                    
                //     Rigidbody rb = GetComponent<Rigidbody>();
                //     rb.constraints = RigidbodyConstraints.FreezePosition | RigidbodyConstraints.FreezeRotation;
                //     rb.useGravity = false;
                //     // rb.constraints = RigidbodyConstraints.FreezePosition;
                // }
            }
        }
    }
}

