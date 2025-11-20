using UnityEngine;

namespace ARdomDash
{
    public enum CharacterState
    {
        Idle,
        Ready,
        Running,
        Jumping,
        Falling
    }
    public class ARdomDashCharacterController : MonoBehaviour
    {
        // Serialized fields
        [Header("Subscriptable Objects")]
        [Tooltip("Reference to session settings")]
        [SerializeField]
        private SessionSettings _session;

        private CharacterState _currentState = CharacterState.Idle;
        private CharacterState _prevState = CharacterState.Idle;
        private SessionState _prevSessionState;

        public CharacterState CurrentState
        {
            get => _currentState;
            set
            {
                _currentState = value;
                Debug.Log($"Character state changed to: {_currentState}");
            }
        }
        private Animator _animator;

        private void Awake()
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

        }

        // Update is called once per frame
        void Update()
        {
            UpdateStateFrom(_session.state);
            UpdateAnimator();
        }

        public void GetReady()
        {
            _currentState = CharacterState.Ready;
        }

        private void UpdateStateFrom(SessionState state)
        {
            switch (state)
            {
                case SessionState.Scanning:
                    _currentState = CharacterState.Idle;
                    break;
                case SessionState.Countdown:
                    _currentState = CharacterState.Ready;
                    break;
                case SessionState.Playing:
                    _currentState = CharacterState.Running;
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

            if (_currentState == _prevState)
            {
                return;
            }

            _prevState = _currentState;

            Debug.Log($"Updating animator to state: {_currentState}");

            switch (_currentState)
            {
                case CharacterState.Idle:
                    break;
                case CharacterState.Ready:
                    _animator.SetTrigger("to_ready");
                    break;
                case CharacterState.Running:
                    break;
                case CharacterState.Jumping:
                    break;
                case CharacterState.Falling:
                    break;
                default:
                    Debug.LogWarning("Unknown character state");
                    break;
            }
        }
    }
}

