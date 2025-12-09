using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

namespace ARdomDash
{
    public class PathManager : MonoBehaviour
    {
        // Serialized fields
        [Header("Subscriptable Objects")]
        [Tooltip("Reference to path")]
        [SerializeField]
        private GameObject _path;

        [Tooltip("Straight cell prefab")]
        [SerializeField]
        private GameObject _straightCellPrefab;

        [Tooltip("Turn right cell prefab")]
        [SerializeField]
        private GameObject _turnRightCellPrefab;

        [Tooltip("Turn left cell prefab")]
        [SerializeField]
        private GameObject _turnLeftCellPrefab;

        // Private attributes
        private Queue<GameObject> _allCells = new Queue<GameObject>();

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            Debug.Log("A new plane was created");
        }

        // Update is called once per frame
        void Update()
        {
            
        }

        public void AddCell(Cell cell)
        {
            GameObject obj;

            switch(cell.Code)
            {
                case Code.STRAIGHT:
                    obj = Instantiate(_straightCellPrefab);
                    break;
                case Code.TURN_LEFT:
                    obj = Instantiate(_turnLeftCellPrefab);
                    break;
                case Code.TURN_RIGHT:
                    obj = Instantiate(_turnRightCellPrefab);
                    break;
                default:
                    throw new Exception("Unknown cell code");
            } 

            obj.name += $"_{cell.Row}_{cell.Col}";
            obj.transform.parent = _path.transform;

            float x = (cell.Col - 5) * 0.4f;
            float y = (5 - cell.Row) * 0.4f;

            obj.transform.localPosition = new Vector3(x, 0f, y);
            obj.transform.localRotation = Quaternion.identity;
            obj.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);

            switch (cell.Direction)
            {
                case Direction.NORTH:
                    break;
                case Direction.SOUTH:
                    obj.transform.Rotate(0f, 180f, 0f, Space.Self);
                    break;
                case Direction.EAST:
                    obj.transform.Rotate(0f, 90f, 0f, Space.Self);
                    break;
                case Direction.WEST:
                    obj.transform.Rotate(0f, -90f, 0f, Space.Self);
                    break;
                default:
                    Debug.LogError("Unexpected direction");
                    break;
            }

            _allCells.Enqueue(obj);
        }

        public void PopTailCell()
        {
            GameObject tailCell = _allCells.Dequeue();
            Destroy(tailCell);
        }
    }
}