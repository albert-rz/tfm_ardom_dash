using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

namespace ARdomDash
{
    public class GameManager : MonoBehaviour
    {
        // Serialized fields
        [Header("Subscriptable Objects")]
        [Tooltip("Reference to session settings")]
        [SerializeField]
        private SessionSettings _session;

        [Header("Prefabs")]
        [SerializeField]
        private GameObject _planePrefab;

        [SerializeField]
        private GameObject _debugPlanePrefab;

        [Tooltip("Reference to character controller object")]
        [SerializeField]
        private ARdomDashCharacterController _character;

        [Header("References")]
        [Tooltip("Reference to object spawner")]
        [SerializeField]
        private ObjectSpawner spawner;

        [Tooltip("Reference to swipe detector")]
        [SerializeField]
        private SwipeDetector _swipeDetector;

        // Private fields

        // Current plane prefab in use
        private GameObject _currentPlane;


        private void Start()
        {
            _session.state = SessionState.Scanning;

            // Check which references cannot be null
            if (_swipeDetector)
            {
                Debug.Log("Swipe detector found");
            }

            // Initialize spawner
            spawner.objectPrefabs.Add(_planePrefab);
        }

        private void Update()
        {
            if (_session.debugMode)
            {
                _currentPlane = _debugPlanePrefab;
            }
            else
            {
                _currentPlane = _planePrefab;
            }

            switch (_session.state)
            {
                case SessionState.Scanning:
                    HandleScan();
                    break;

                case SessionState.Countdown:
                    break;

                case SessionState.Playing:
                    break;
            }
        }

        public void HandleScan()
        {
            if (spawner == null)
            {
                return;
            }

            _session.planeActive = GameObject.FindWithTag("ReferencePlane") != null;
            // Debug.Log($"Plane active: {_planeActive} Num objects to spawn: {spawner.objectPrefabs.Count} Contains prefab: {spawner.objectPrefabs.Contains(_currentPlane)}");

            GameObject res = GameObject.FindWithTag("Character");
            if (res != null)
            {
                _character = res.GetComponent<ARdomDashCharacterController>();
            }

            if (_session.planeActive)
            {
                spawner.objectPrefabs.Clear();
            }
            else
            {
                if (!spawner.objectPrefabs.Contains(_currentPlane))
                {
                    Debug.Log($"Using plane prefab: {_currentPlane.name}");
                    spawner.objectPrefabs.Clear();
                    spawner.objectPrefabs.Add(_currentPlane);
                }
            }
        }

        public void HandleSwipe(SwipeDirection direction)
        {
            switch (direction)
            {
                case SwipeDirection.Up:
                    _character.Jump();
                    break;
                case SwipeDirection.Down:
                    _character.Roll();
                    break;
                case SwipeDirection.Right:
                    _character.TurnRight();
                    break;
                case SwipeDirection.Left:
                    _character.TurnLeft();
                    break;
                default:
                    break;
            }

        }
    }   
}
