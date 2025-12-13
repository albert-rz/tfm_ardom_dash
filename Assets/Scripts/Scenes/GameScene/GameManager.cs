using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

namespace ARdomDash
{
    public class GameManager : MonoBehaviour
    {
        // Serialized fields
        [Header("Prefabs")]
        [SerializeField]
        private GameObject _planePrefab;

        [Header("References")]
        [Tooltip("Reference to object spawner")]
        [SerializeField]
        private ObjectSpawner spawner;

        [Tooltip("Reference to swipe detector")]
        [SerializeField]
        private SwipeDetector _swipeDetector;

        // Subscriptable objects
        private SessionSettings _session;

        // Private fields

        // Current plane prefab in use
        private GameObject _currentPlane;
        
        private void OnEnable()
        {
            // Get settings
            _session = Resources.Load<SessionSettings>("SessionSettings");
            if (_session == null)
            {
                Debug.LogError("Session settings not found!");   
            }
        }

        private void Start()
        {
            // Check subscriptable objects
            Debug.Log($"Session found: {_session != null}");
            Debug.Log($"Plane prefab found: {_planePrefab != null}");
            Debug.Log($"Swipe detector found: {_swipeDetector != null}");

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
            }
            else
            {
                _session.planeActive = false;
            }
            #endif

            // Init session state
            #if UNITY_EDITOR
            _session.state = SessionState.InitCountdown;
            #else
            _session.state = SessionState.Scanning;
            #endif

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
                    _session.state = SessionState.Countdown;
                    break;

                case SessionState.Countdown:
                    break;

                case SessionState.InitPlaying:
                    _session.state = SessionState.Playing;
                    break;

                case SessionState.Playing:
                    break;
            }
        }

        public void OnApplicationQuit()
        {
            _session.state = SessionState.Init;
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
    }
}
