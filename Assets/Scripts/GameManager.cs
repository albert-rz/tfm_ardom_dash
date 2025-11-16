using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

namespace ARdomDash
{
    public enum GameState
    {
        Scanning,
        Countdown,
        Playing,
    }
    public class GameManager : MonoBehaviour
    {
        [SerializeField]
        private GameSettings _settings;

        [SerializeField]
        private GameObject _planePrefab;

        [SerializeField]
        private GameObject _debugPlanePrefab;

        [SerializeField]
        private ObjectSpawner spawner;

        private GameState _currentState = GameState.Scanning;

        public GameState CurrentState
        {
            get => _currentState;
        }

        private GameObject _currentPlane;

        private bool _planeActive = false;

        public bool PlaneActive
        {
            get => _planeActive;
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {
            spawner.objectPrefabs.Add(_planePrefab);
        }

        // Update is called once per frame
        private void Update()
        {
            if (_settings.debugMode)
            {
                _currentPlane = _debugPlanePrefab;
            }
            else
            {
                _currentPlane = _planePrefab;
            }

            switch (_currentState)
            {
                case GameState.Scanning:
                    _planeActive = GameObject.FindWithTag("ReferencePlane") != null;
                    // Debug.Log($"Plane active: {_planeActive} Num objects to spawn: {spawner.objectPrefabs.Count} Contains prefab: {spawner.objectPrefabs.Contains(_currentPlane)}");
                    
                    // foreach (var obj in spawner.objectPrefabs)
                    // {
                    //     Debug.Log($"Spawned object: {obj.name}");
                    // }

                    if (_planeActive)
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

                    break;
                case GameState.Countdown:
                    break;

                case GameState.Playing:
                    break;
            }
        }

        public void StartPlaying()
        {
            _currentState = GameState.Countdown;
        }
    }   
}
