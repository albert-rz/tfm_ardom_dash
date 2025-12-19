using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

namespace ARdomDash
{
    public class GameManager : MonoBehaviour
    {
        // Events
        public static event Action OnResetPath;
        public static event Action OnResetCharacter;

        // Serialized fields
        [Header("Prefabs")]
        [SerializeField]
        private GameObject _planePrefab;

        [Header("References")]
        [Tooltip("Reference to object spawner")]
        [SerializeField]
        private ObjectSpawner spawner;

        // Subscriptable objects
        private SessionSettings _session;
        // Private fields
        private CharacterSettings _character;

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

            _character = Resources.Load<CharacterSettings>("CharacterSettings");
            if (_character == null)
            {
                Debug.LogError("Character settings not found");
            }
        }

        private void Start()
        {
            // Check subscriptable objects
            Debug.Log($"Session found: {_session != null}");
            Debug.Log($"Plane prefab found: {_planePrefab != null}");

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
            spawner.objectPrefabs.Add(_planePrefab);
            #endif            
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
                    if (_character.state == CharacterState.Dead)
                    {
                        _session.state = SessionState.Continue;
                    }
                    break;

                case SessionState.Continue:
                    break;

                case SessionState.Reset:
                    OnResetPath?.Invoke();
                    OnResetCharacter?.Invoke();
                    _session.state = SessionState.InitCountdown;
                    break;

                default:
                    break;
            }
        }

        public void OnApplicationQuit()
        {
            _session.state = SessionState.Init;
            _character.state = CharacterState.Idle;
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
