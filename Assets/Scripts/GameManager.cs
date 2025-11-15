using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

namespace ARdomDash
{
    public enum GameState
    {
        Scanning,
        Playing,
    }
    public class GameManager : MonoBehaviour
    {
        [SerializeField]
        private GameObject planePrefab;

        [SerializeField]
        private ObjectSpawner spawner;

        private GameState _currentState = GameState.Scanning;

        public GameState CurrentState
        {
            get => _currentState;
        }

        private bool _planeActive = false;

        public bool PlaneActive
        {
            get => _planeActive;
        }

        // Settings related attributes
        private bool _musicEnabled = false;
        public bool MusicEnabled
        {
            get => _musicEnabled;
            set
            {
                _musicEnabled = value;
                Debug.Log($"Music enabled: {_musicEnabled}");
            }
        }

        private bool _soundEffectsEnabled = false;
        public bool SoundEffectsEnabled
        {
            get => _soundEffectsEnabled;
            set
            {
                _soundEffectsEnabled = value;
                Debug.Log($"Sound effects enabled: {_soundEffectsEnabled}");
            }
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {
            spawner.objectPrefabs.Add(planePrefab);
        }

        // Update is called once per frame
        private void Update()
        {
            switch (_currentState)
            {
                case GameState.Scanning:
                    _planeActive = GameObject.FindWithTag("ReferencePlane") != null;
                    // Debug.Log($"Plane active: {_planeActive} Num objects to spawn: {spawner.objectPrefabs.Count} Contains prefab: {spawner.objectPrefabs.Contains(planePrefab)}");

                    if (_planeActive)
                    {
                        spawner.objectPrefabs.Clear();
                    }
                    else
                    {
                        if (!spawner.objectPrefabs.Contains(planePrefab))
                        {
                            spawner.objectPrefabs.Add(planePrefab);
                        }
                    }

                    break;
                case GameState.Playing:
                    break;
            }
        }
    }   
}
