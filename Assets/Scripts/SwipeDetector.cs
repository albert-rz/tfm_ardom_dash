using System;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.InputSystem;

using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

namespace ARdomDash
{
    public enum SwipeDirection
    {
        None,
        Left,
        Right,
        Up,
        Down,
    }
    public class SwipeDetector : MonoBehaviour
    {
        // Events
        public static event Action OnJump;
        public static event Action OnTurnRight;
        public static event Action OnTurnLeft;
        public static event Action OnRoll;

        // // Serialized fields
        // [Header("References")]
        // [SerializeField]
        // [Tooltip("Reference to game manager object")]
        // private GameManager _gameManager;

        // Other attributes
        
        // Minimum distance (in pixels) for a swipe to be registered
        private float _minDist = 50f;

        // Maximum time (in seconds) for a swipe to be registered
        private float _maxTime = 0.7f;

        private Vector2 _startPos;
        private float _startTime;
        private bool _swiping = false;

        private void Start()
        {
            // // Check references
            // if (_gameManager == null)
            // {
            //     Debug.LogError("Unknown game manager");
            // }
        }

        private void OnEnable()
        {
            // Allow touch support and make it work in the editor too
            EnhancedTouchSupport.Enable();
            TouchSimulation.Enable();

            Touch.onFingerDown += HandleFingerDown;
            Touch.onFingerUp += HandleFingerUp;
        }

        private void OnDisable()
        {
            Touch.onFingerDown -= HandleFingerDown;
            Touch.onFingerUp -= HandleFingerUp;
        }

        public void Update()
        {
            HandleKeyboardInputs();
        }

        private void HandleFingerDown(Finger finger)
        {
            _swiping = true;
            _startPos = finger.screenPosition;
            _startTime = Time.time;
        }

        private void HandleFingerUp(Finger finger)
        {
            if (!_swiping)
            {
                return;
            }

            Vector2 endPos = finger.screenPosition;
            float duration = Time.time - _startTime;

            DetectSwipe(_startPos, endPos, duration);
            _swiping = false;
        }

        private void DetectSwipe(Vector2 start, Vector2 end, float time)
        {
            Vector2 delta = end - start;

            if (delta.magnitude < _minDist) return;
            if (time > _maxTime) return;

            Vector2 abs = new Vector2(Mathf.Abs(delta.x), Mathf.Abs(delta.y));

            if (abs.x > abs.y)
            {
                if (delta.x > 0)
                {
                    Debug.Log("Swipe Right");
                    // _gameManager.HandleSwipe(SwipeDirection.Right);
                    OnTurnRight?.Invoke();
                }
                else
                {   
                    Debug.Log("Swipe Left");
                    // _gameManager.HandleSwipe(SwipeDirection.Left);
                    OnTurnLeft?.Invoke();
                }
            }
            else
            {
                if (delta.y > 0)
                {
                    Debug.Log("Swipe Up");
                    // _gameManager.HandleSwipe(SwipeDirection.Up);
                    OnJump?.Invoke();
                }
                else
                {
                    Debug.Log("Swipe Down");
                    // _gameManager.HandleSwipe(SwipeDirection.Down);
                    OnRoll?.Invoke();
                }
            }
        }

        public void HandleKeyboardInputs()
        {
            if (Keyboard.current.iKey.wasPressedThisFrame)
            {
                OnJump?.Invoke();
            }
            else if (Keyboard.current.kKey.wasPressedThisFrame)
            {
                OnRoll?.Invoke();
            }
            else if (Keyboard.current.lKey.wasPressedThisFrame)
            {
                OnTurnRight?.Invoke();
            }
            else if (Keyboard.current.jKey.wasPressedThisFrame)
            {
                OnTurnLeft?.Invoke();
            }
        }
    }
}