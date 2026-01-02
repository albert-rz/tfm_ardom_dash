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

        // Scriptable objects
        private SessionSettings _session;
        private PlayerSettings _player;

        // Private fields

        // Current plane prefab in use
        private GameObject _currentPlane;

        private AudioSource _music;
        
        private void Awake()
        {
            // Get settings
            _session = Utils.LoadSession();
            _player = Utils.LoadPlayerSettings();

            // Setup music
            _music = gameObject.AddComponent<AudioSource>();
            _music.loop = true;
            _music.volume = 0.1f;
            _music.clip = Resources.Load<AudioClip>("Music/GameSceneSong");
        }

        void Start()
        {
            _music.Play();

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

        void Update()
        {
            // Update (pause/play) music
            if (_session.musicEnabled)
            {
                if (!_music.isPlaying)
                    _music.Play();
            }
            else
            {
                if (_music.isPlaying)
                    _music.Pause();
            }

            // Very dirty, but check missions in right here
            // I know it's not the best place, but TFM finishes in some hours
            _session.achievedMission1 = _session.rewards >= 50;
            _session.achievedMission2 = _session.meters >= 100;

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
                    if (_player.state == PlayerState.Dead)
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
            _player.state = PlayerState.Idle;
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
