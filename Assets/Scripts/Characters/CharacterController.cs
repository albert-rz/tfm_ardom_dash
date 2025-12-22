using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TextCore.Text;

namespace ARdomDash
{
    public class ARdomDashCharacterController : MonoBehaviour
    {
        // Events
        public static event Action OnCellPassed;

        // Subscriptable objects
        private SessionSettings _session;

        private CharacterSettings _character;
        
        // Private fields
        private CharacterState _prevState = CharacterState.Idle;
        private SessionState _prevSessionState = SessionState.Init;

        private Animator _animator;

        private Vector3 _startPos;
        private Quaternion _startRot;

        private float _rotationSpeed = 720f; // degrees per second
        private bool _isRotating = false;
        private Quaternion _targetRotation;

        private Vector3 _targetPosition;
        private GameObject _currentCell;

        private float _speed = 0.15f;

        public void OnEnable()
        {
            // Get settings
            _session = Resources.Load<SessionSettings>("SessionSettings");
            if (_session == null)
            {
                Debug.LogError("Session settings not found!");   
            }

            _character = Resources.Load<CharacterSettings>("CharacterSettings");
            if (_character == null)
            {
                Debug.LogError("Character settings not found");
            }

            // Init events
            SwipeDetector.OnJump += Jump;
            SwipeDetector.OnTurnRight += TurnRight;
            SwipeDetector.OnTurnLeft += TurnLeft;
            SwipeDetector.OnRoll += Roll;
            GameManager.OnResetCharacter += ResetCharacter;
        }

        public void OnDisable()
        {
            // Remove events
            SwipeDetector.OnJump -= Jump;
            SwipeDetector.OnTurnRight -= TurnRight;
            SwipeDetector.OnTurnLeft -= TurnLeft;
            SwipeDetector.OnRoll -= Roll;
            GameManager.OnResetCharacter -= ResetCharacter;
        }

        public void Awake()
        {
            _animator = GetComponentInChildren<Animator>();
            if (_animator == null)
            {
                Debug.LogError("Animator component not found");
            }
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _startPos = transform.position;
            _startRot = transform.rotation;

            _session.meters = 0;
            _session.rewards = 0;

            ClearAllTriggers();
        }

        private void ResetCharacter()
        {
            transform.position = _startPos;
            transform.rotation = _startRot;

            _animator.SetTrigger("reset");

            _session.meters = 0;
            _session.rewards = 0;
        }

        // Update is called once per frame
        void Update()
        {
            // LookForWaypoints();

            // if (_character.state != CharacterState.Idle && _character.state != CharacterState.Dead)
            if (_character.state != CharacterState.Dead && _character.state != CharacterState.Falling)
            {
                Transform animTransform = transform.GetChild(0);
                animTransform.localPosition = Vector3.zero;
                animTransform.localRotation = Quaternion.identity;
            }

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

        // private void LookForWaypoints()
        // {
        //     var origin = transform.position + new Vector3(0f, 0f, 0f);
        //     var direction = transform.forward;
        //     var distance = 1f;

        //     RaycastHit hit;

        //     LayerMask mask = LayerMask.GetMask("WaypointStraight");
        //     var foo = Physics.Raycast(origin, direction, distance, mask);
            
        //     if (foo)
        //     {
        //         Debug.DrawRay(origin, direction * distance, Color.green);
        //     }
        //     else
        //     {
        //         Debug.DrawRay(origin, direction * distance, Color.red);
        //     }
        // }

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
                case SessionState.Continue:
                    break;
                default:
                    Debug.LogError($"Unknown session state: {state}");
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
                    _animator.SetBool("running", false);
                    _animator.SetTrigger("falling");
                    break;
                case CharacterState.Dead:
                    break;
                default:
                    Debug.LogWarning("Unknown character state");
                    break;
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
            else if (other.gameObject.layer == Layers.WAYPOINT_TURN_RIGHT)
            {
                // #if UNITY_EDITOR
                // TurnRight();
                // #endif
                TurnRight();
            }
            else if (other.gameObject.layer == Layers.WAYPOINT_TURN_LEFT)
            {
                // #if UNITY_EDITOR
                // TurnLeft();
                // #endif
                TurnLeft();
            }
            else if (other.gameObject.layer == Layers.GROUND)
            {
                Debug.Log($"Character is in new cell: {other.gameObject.transform.position}");
            }
            else if (other.gameObject.layer == Layers.POOL_BASE)
            {
                // Nothing
            }
            else if (other.gameObject.layer == Layers.DIAMOND)
            {
                Debug.Log("New reward");
                _session.rewards += 1;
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
                // Debug.Log("Character hit wall");
            }
            else if (collision.collider.gameObject.layer == Layers.GROUND)
            {
                // Debug.Log($"Character is in new cell: {collision.collider.gameObject.transform.position}");
                _currentCell = collision.collider.gameObject;
            }
            else if (collision.collider.gameObject.layer == Layers.POOL_BASE)
            {
                // Debug.Log("Character is at the bottom of the pool");
                _character.state = CharacterState.Dead;
            }
            else if (collision.collider.gameObject.layer == Layers.BARRIER)
            {
                // Debug.Log($"Collision with barrier: {collision.collider.gameObject.name} parent: {collision.collider.gameObject.transform.parent}");
            }
            else
            {
                // Debug.Log($"Collision with {collision.collider.gameObject.layer}");
            }
        }

        public void OnDrown()
        {
            _character.state = CharacterState.Dead;
        }
    }
}

