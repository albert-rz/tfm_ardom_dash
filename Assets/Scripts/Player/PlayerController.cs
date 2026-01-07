using System;
using System.IO;
using UnityEngine;

namespace ARdomDash
{
    public class PlayerController : MonoBehaviour
    {
        // Events
        public static event Action OnCellPassed;

        // Scriptable objects
        private SessionSettings _session;
        private PlayerSettings _player;
        
        // Private fields
        private PlayerState _prevState = PlayerState.Idle;
        private SessionState _prevSessionState = SessionState.Init;

        private Animator _animator;

        private Vector3 _startPos;
        private Quaternion _startRot;

        private float _rotationSpeed = 720f; // degrees per second
        private bool _isRotating = false;
        private Quaternion _targetRotation;

        private Vector3 _targetPosition;
        private GameObject _currentCell;

        private const float _RUN_SPEED = 0.15f;
        private const float _STUMBLE_SPEED = 0.1f;
        private float _speed = _RUN_SPEED;

        // Properties
        public bool Jumping => _player.state == PlayerState.Jumping;
        public bool Running => _player.state == PlayerState.Running;

        public bool Rolling => _player.state == PlayerState.Rolling;

        public bool Stumbling => _player.state == PlayerState.Stumbling;

        public bool Moving => Jumping || Running || Rolling || Stumbling;
        public bool Grounded => _player.grounded;

        public bool Dying => _player.state == PlayerState.DyingForward || _player.state == PlayerState.SlowlyDyingForward || _player.state == PlayerState.Falling;
        public bool Dead => _player.state == PlayerState.Dead;

        public void OnEnable()
        {
            // Init events
            SwipeDetector.OnJump += Jump;
            SwipeDetector.OnSwipeRight += OnSwipeRight;
            SwipeDetector.OnSwipeLeft += OnSwipeLeft;
            SwipeDetector.OnRoll += Roll;
            GameManager.OnResetCharacter += ResetCharacter;

            // Just in case, player remains frozen until path is ready
            Freeze();
            PathManager.OnPathReady += Unfreeze;
        }

        public void OnDisable()
        {
            // Remove events
            SwipeDetector.OnJump -= Jump;
            SwipeDetector.OnSwipeRight -= OnSwipeRight;
            SwipeDetector.OnSwipeLeft -= OnSwipeLeft;
            SwipeDetector.OnRoll -= Roll;
            GameManager.OnResetCharacter -= ResetCharacter;
            PathManager.OnPathReady -= Unfreeze;
        }

        void Awake()
        {
            _session = Utils.LoadSession();
            _player = Utils.LoadPlayerSettings();

            _animator = GetComponentInChildren<Animator>();
            if (_animator == null)
            {
                Debug.LogError("Animator component not found");
            }

        }

        void Start()
        {
            _startPos = transform.position;
            _startRot = transform.rotation;

            _session.meters = 0;
            _session.rewards = 0;

            // Clear all triggers
            foreach (AnimatorControllerParameter param in _animator.parameters)
            {
                if (param.type == AnimatorControllerParameterType.Trigger)
                {
                    _animator.ResetTrigger(param.name);
                }
            }

            // Disable head collider
            EnableObstacleCollider("HeadCollider", false);

            // Init waypoint detectors and colliders
            transform.Find("StraightWaypointDetector")
                .gameObject
                .GetComponent<WaypointDetector>()
                .Init(Tags.WAYPOINT_STRAIGHT, MoveTo, Color.green);

            transform.Find("BombCollider")
                .gameObject.GetComponent<ObjectDetector>()
                .Init(Tags.BOMB, DieForward);

            transform.Find("SwiperRollCollider")
                .gameObject.GetComponent<ObjectDetector>()
                .Init(Tags.SWIPER_ROLL, SlowlyDieForward);

            // Init detectors used for testing
            if (_player.autopilot)
            {
                transform.Find("RightWaypointDetector")
                    .gameObject.GetComponent<WaypointDetector>()
                    .Init(Tags.WAYPOINT_TURN_RIGHT, TurnRight, Color.blue);

                transform.Find("LeftWaypointDetector")
                    .gameObject.GetComponent<WaypointDetector>()
                    .Init(Tags.WAYPOINT_TURN_LEFT, TurnLeft, Color.red);

                transform.Find("DiamondDetector")
                    .gameObject.GetComponent<ObjectDetector>()
                    .Init(Tags.DIAMOND_GREEN, Jump);

                transform.Find("HoleDetector")
                    .gameObject.GetComponent<ObjectDetector>()
                    .Init(Tags.HOLE, Jump);

                transform.Find("BombDetector")
                    .gameObject.GetComponent<ObjectDetector>()
                    .Init(Tags.BOMB, Jump);

                transform.Find("SwiperRollDetector")
                    .gameObject.GetComponent<ObjectDetector>()
                    .Init(Tags.SWIPER_ROLL, Roll);
            }
        }

        private void ResetCharacter()
        {
            transform.position = _startPos;
            transform.rotation = _startRot;

            _animator.SetTrigger("reset");

            _session.meters = 0;
            _session.rewards = 0;

            Unfreeze();
        }

        void Update()
        {
            if (_player.state != PlayerState.Dead && _player.state != PlayerState.Falling)
            {
                Transform animTransform = transform.GetChild(0);
                animTransform.localPosition = Vector3.zero;
                animTransform.localRotation = Quaternion.identity;
            }

            UpdateStateFrom(_session.state);
            UpdateGrounded();
            UpdateAnimator();

            if (!Moving)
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

            if (!Grounded && !Jumping)
            {
                _player.state = PlayerState.Falling;
                Freeze();
                return;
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
                    _player.state = PlayerState.Idle;
                    break;
                case SessionState.InitCountdown:
                case SessionState.Countdown:
                    _player.state = PlayerState.Ready;
                    break;
                case SessionState.InitPlaying:
                case SessionState.Playing:
                    _player.state = PlayerState.Running;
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
            if (_player.state  == _prevState)
            {
                return;
            }

            Debug.Log($"Updating animator from {_prevState} to : {_player.state }");
            _prevState = _player.state ;

            // ClearAllTriggers();

            switch (_player.state )
            {
                case PlayerState.Idle:
                    break;
                case PlayerState.Ready:
                    _animator.SetTrigger("ready");
                    break;
                case PlayerState.Running:
                    _animator.SetBool("running", true);
                    break;
                case PlayerState.Jumping:
                    _animator.SetTrigger("jump");
                    break;
                case PlayerState.Rolling:
                    _animator.SetTrigger("roll");
                    break;
                case PlayerState.Stumbling:
                    _animator.SetBool("running", false);
                    _animator.SetTrigger("stumble");
                    break;
                case PlayerState.Falling:
                    _animator.SetBool("running", false);
                    _animator.SetTrigger("falling");
                    break;
                case PlayerState.DyingForward:
                    _animator.SetBool("running", false);
                    _animator.SetTrigger("dieForward");
                    break;
                case PlayerState.SlowlyDyingForward:
                    _animator.SetBool("running", false);
                    _animator.SetTrigger("slowlyDieForward");
                    break;
                case PlayerState.Dead:
                    break;
                default:
                    Debug.LogWarning("Unknown character state");
                    break;
            }
        }

        private void UpdateGrounded()
        {
            var origin = transform.position + new Vector3(0f, 0.05f, 0.005f);
            var direction = Vector3.down;
            var distance = 0.1f;

            LayerMask mask = LayerMask.GetMask("Ground");
            _player.grounded = Physics.Raycast(origin, direction, distance, mask);
            
            if (_player.grounded)
            {
                Debug.DrawRay(origin, Vector3.down * distance, Color.green);
            }
            else
            {
                Debug.DrawRay(origin, Vector3.down * distance, Color.red);
            }
        }

        public void MoveTo(Vector3 targetPosition)
        {
            _targetPosition = targetPosition;
        }

        public void Jump()
        {
            if (!Running)
            {
                Debug.Log($"Skip jump because character is not running - state: {_player.state}");
                return;
            }

            if (Dying || Dead)
            {
                Debug.Log("Skip because character is about to die");
                return;
            }

            Debug.Log("Jump!");
            _player.state = PlayerState.Jumping;

            // While jumping, do not collide with bombs
            EnableObstacleCollider("BombCollider", false);

            // While jumping, enable collecting diamond with the head
            EnableObstacleCollider("HeadCollider", true);
        }

        public void OnJumpEnded()
        {
            Debug.Log("Jump ended!");
            _player.state = PlayerState.Running;

            EnableObstacleCollider("BombCollider", true);
            EnableObstacleCollider("HeadCollider", false);
        }

        public void Roll()
        {
            if (!Running)
            {
                Debug.Log($"Skip roll because character is not running - state: {_player.state}");
                return;
            }

            if (Dying || Dead)
            {
                Debug.Log("Skip because character is about to die");
                return;
            }

            Debug.Log("Rolling");
            _player.state = PlayerState.Rolling;
            EnableObstacleCollider("SwiperRollCollider", false);
        }

        public void OnRollEnded()
        {
            Debug.Log("Roll ended");
            _player.state = PlayerState.Running;
            EnableObstacleCollider("SwiperRollCollider", true);
        }

        public void TurnRight()
        {
            if (!Moving)
            {
                Debug.Log($"Skip turn right - state: {_player.state}");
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

        public void OnSwipeRight()
        {
            if (Dying || Dead)
            {
                Debug.Log($"Skip because character is about to die");
                return;
            }

            if (!_currentCell.CompareTag(Tags.TURN_RIGHT_CELL))
            {
                // Stumble();
                return;
            }

            TurnRight();
        }

        public void TurnLeft()
        {
            if (!Moving)
            {
                Debug.Log($"Skip turn left - state: {_player.state}");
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

        public void OnSwipeLeft()
        {
            if (Dying || Dead)
            {
                Debug.Log("Skip because character is about to die");
                return;
            }

            if (!_currentCell.CompareTag(Tags.TURN_LEFT_CELL))
            {
                // Stumble();
                return;
            }

            TurnLeft();
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.layer == Layers.GROUND)
            {
                Debug.Log($"Character is in new cell: {other.gameObject.transform.position} {other.tag}");
            }
        }

        void OnTriggerExit(Collider other)
        {
            if (other.gameObject.layer == Layers.GROUND)
            {
                if (other.gameObject.transform.position != _currentCell.transform.position)
                {
                    Debug.Log($"Passed cell in pos: {other.gameObject.transform.position}");
                    _session.meters += 1;
                    OnCellPassed?.Invoke();
                }
            }
        }

        void OnCollisionEnter(Collision collision)
        {
            if (collision.collider.gameObject.layer == Layers.BARRIER)
            {
                // Debug.Log($"Collision with barrier: {collision.collider.gameObject.name} parent: {collision.collider.gameObject.transform.parent}");
            }
            else if (collision.collider.gameObject.layer == Layers.DIAMOND)
            {
                HandleReward(collision.collider.gameObject);
            }
            else if (collision.collider.gameObject.layer == Layers.WALL)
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
                _player.state = PlayerState.Dead;
            }
            else
            {
                // Debug.Log($"Collision with {collision.collider.gameObject.layer}");
            }
        }

        public void OnDrown()
        {
            _player.state = PlayerState.Dead;
        }

        public void HandleReward(GameObject reward)
        {
            if (reward.CompareTag(Tags.DIAMOND_YELLOW))
            {
                _session.rewards += 1;
                SoundJukebox.Instance.PlaySound(GameSound.GLASS_CLING);
                reward.GetComponent<RewardController>().Collect();
            }
            else if (reward.CompareTag(Tags.DIAMOND_GREEN))
            {
                if (Jumping)
                {
                    _session.rewards += 5;  
                    SoundJukebox.Instance.PlaySound(GameSound.METAL_CLING);
                    reward.GetComponent<RewardController>().Collect();   
                }           
            }
            else
            {
                Debug.LogError($"Unknown reward tag: {reward.tag}");
            }
        }

        public void DieForward()
        {
            _player.state = PlayerState.DyingForward;
            Freeze();
        }

        public void OnDieForwardEnded()
        {
            _player.state = PlayerState.Dead;
        }

        public void SlowlyDieForward()
        {
            _player.state = PlayerState.SlowlyDyingForward;
            Freeze();
        }

        public void OnSlowlyDyingForwardEnded()
        {
            _player.state = PlayerState.Dead;
        }

        private void EnableObstacleCollider(string collider, bool value)
        {
            transform.Find(collider).gameObject.SetActive(value);
        }

        private void Freeze()
        {
            GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
        }

        private void Unfreeze()
        {
            GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotation;
        }

        public void Stumble()
        {
            _player.state = PlayerState.Stumbling;
            _speed = _STUMBLE_SPEED;
        }

        public void OnStumbleEnd()
        {
            // That's something teeeeeeerrible
            _player.state = PlayerState.Running;
            _speed = _RUN_SPEED;
        }
    }
}

