using System.Collections.Generic;
using Unity.Collections;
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

        private PathGenerator _pathGen;
        private PathManager _pathManager;


        private void Start()
        {
            // Check subscriptable objects
            Debug.Log($"Session found: {_session ==null}");
            Debug.Log($"Plane prefab found: {_planePrefab == null}");
            Debug.Log($"Swipe detector found: {_swipeDetector == null}");

            #if UNITY_EDITOR
            Debug.Log("Within Unity Editor - Instantiating _planePrefab");
            Debug.Log("Deleting nasty object");
            Destroy(GameObject.Find("Interaction Affordance"));

            _session.state = SessionState.Countdown;

            Instantiate(_planePrefab);
            GameObject planeObj = GameObject.FindWithTag("ReferencePlane");
            if (planeObj != null)
            {
                _session.planeActive = true;
                _pathManager = planeObj.GetComponent<PathManager>();
            }
            else
            {
                _session.planeActive = false;
                _pathManager = null;
            }
            #endif

            // Init session state
            #if UNITY_EDITOR
            _session.state = SessionState.InitCountdown;
            #else
            _session.state = SessionState.Scanning;
            #endif

            // Initialize path generator
            _pathGen = new PathGenerator();
            _pathGen.Start();
            _pathGen.Show(true);

            // Initialize spawner
            spawner.objectPrefabs.Add(_planePrefab);
        }

        private void Update()
        {
            _currentPlane = _planePrefab;

            switch (_session.state)
            {
                case SessionState.Scanning:
                    HandleScan();
                    break;

                case SessionState.InitCountdown:
                    HandleInitCountdown();
                    _session.state = SessionState.Countdown;
                    break;

                case SessionState.Countdown:
                    break;

                case SessionState.InitPlaying:
                    InvokeRepeating("AddAndPop", 0f, 0.1f);
                    _session.state = SessionState.Playing;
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

            _session.planeActive = GameObject.FindWithTag("ReferencePlane");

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

        public void HandleInitCountdown()
        {
            if (!_session.planeActive)
            {
                Debug.LogError("We shouldn't be here");
                return;
            }

            _pathManager = GameObject.FindWithTag("ReferencePlane").GetComponent<PathManager>();
            if (_pathManager == null)
            {
                Debug.Log("There is no object with tag: ReferencePlane");
                return;
            }
          
            // _character = GameObject.FindWithTag("Character").GetComponent<ARdomDashCharacterController>();
            // if (_character == null)
            // {
            //     Debug.Log("There is no object with tag: Character");
            //     return;
            // }

            foreach (Cell cell in _pathGen.VisibleCells)
            {
                _pathManager.AddCell(cell);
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

        private void AddAndPop()
        {
            Debug.Log("Adding new cell");
            _pathManager.AddCell(_pathGen.NewCell());
            _pathManager.PopTailCell();
        }
    }
}
