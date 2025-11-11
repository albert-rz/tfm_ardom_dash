using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

namespace ARDomDash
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

        private GameState state = GameState.Scanning;
        private bool planeActive = false;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {
            spawner.objectPrefabs.Add(planePrefab);
        }

        // Update is called once per frame
        private void Update()
        {
            switch (state)
            {
                case GameState.Scanning:
                    planeActive = GameObject.FindWithTag("ReferencePlane") != null;
                    // Debug.Log($"Plane active: {planeActive} Num objects to spawn: {spawner.objectPrefabs.Count} Contains prefab: {spawner.objectPrefabs.Contains(planePrefab)}");

                    if (planeActive)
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
