using System;
using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;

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

        [Tooltip("Yellow diamond prefab")]
        [SerializeField]
        private GameObject _yellowDiamond;

        // Scriptable objects
        private SessionSettings _session;

        // Other fields
        private Queue<GameObject> _allCells = new Queue<GameObject>();
        private PathGenerator _pathGen;
        private RewardJukebox _rewardJukebox;

        void OnEnable()
        {
            // Init events
            ARdomDashCharacterController.OnCellPassed += AddAndPop;
            GameManager.OnResetPath += ResetPath;
        }

        void OnDisable()
        {
            ARdomDashCharacterController.OnCellPassed -= AddAndPop;
            GameManager.OnResetPath -= ResetPath;
        }

        void Awake()
        {
            _session = Utils.LoadSession();
        }

        void Start()
        {
            Debug.Log("A new plane was created");
            InitPath();
        }

        void Update()
        {
        }

        public void InitPath()
        {
            // Init path generator
            _pathGen = new PathGenerator();
            _pathGen.Start();
            _pathGen.Show(true);

            // Init reward jukebox
            _rewardJukebox = new RewardJukebox();

            // Add initial cells
            float delay = 0f;
            foreach (Cell cell in _pathGen.VisibleCells)
            {
                // AddCell(cell);
                StartCoroutine(DelayedAddCell(delay, cell, _rewardJukebox.Next()));
                delay += 0.1f;
            }
        }

        public void ResetPath()
        {
            while (_allCells.Count > 0)
            {
                PopTailCell(0f);
            }

            InitPath();
        }
        public void AddCell(Cell cell, GameReward reward)
        {
            // Create cell game object
            GameObject cellObj;

            switch(cell.Code)
            {
                case Code.STRAIGHT:
                    cellObj = Instantiate(_straightCellPrefab, _path.transform);
                    break;
                case Code.TURN_LEFT:
                    cellObj = Instantiate(_turnLeftCellPrefab, _path.transform);
                    break;
                case Code.TURN_RIGHT:
                    cellObj = Instantiate(_turnRightCellPrefab, _path.transform);
                    break;
                default:
                    throw new Exception("Unknown cell code");
            } 

            int center = _pathGen.SIZE / 2;
            float x = (cell.Col - center) * 0.4f;
            float y = (center - cell.Row) * 0.4f;

            cellObj.transform.localPosition = new Vector3(x, 0f, y);
            cellObj.transform.localRotation = Quaternion.identity;
            cellObj.transform.localScale = new Vector3(1f, 1f, 1f);

            switch (cell.Direction)
            {
                case Direction.NORTH:
                    break;
                case Direction.SOUTH:
                    cellObj.transform.Rotate(0f, 180f, 0f, Space.Self);
                    break;
                case Direction.EAST:
                    cellObj.transform.Rotate(0f, 90f, 0f, Space.Self);
                    break;
                case Direction.WEST:
                    cellObj.transform.Rotate(0f, -90f, 0f, Space.Self);
                    break;
                default:
                    Debug.LogError("Unexpected direction");
                    break;
            }

            // Add reward
            if (reward == GameReward.POINTS)
            {
                GameObject pointsObj  = Instantiate(_yellowDiamond, cellObj.GetNamedChild("RefpointOne").transform);
                
                pointsObj.transform.localPosition = new Vector3(0f, 0f, 0f);
                pointsObj.transform.localRotation = Quaternion.identity;
                pointsObj.transform.localScale = new Vector3(0.12f, 0.12f, 0.12f);
            }

            // Show/hide waypoints
            if (_session.showExtras)
            {
                foreach (var obj in gameObject.GetComponentsInChildren<WaypointController>())
                {
                    obj.GetComponentInChildren<Renderer>().enabled = true;
                }
            }

            _allCells.Enqueue(cellObj);
        }

        private IEnumerator DelayedAddCell(float delay, Cell cell, GameReward reward)
        {
            yield return new WaitForSeconds(delay);
            AddCell(cell, reward);
        }

        public void AddAndPop()
        {
            AddCell(_pathGen.NewCell(), _rewardJukebox.Next());
            PopTailCell();
        }

        public void PopTailCell(float delay = 0.5f)
        {
            GameObject tailCell = _allCells.Dequeue();
            Destroy(tailCell, delay);
        }
    }
}