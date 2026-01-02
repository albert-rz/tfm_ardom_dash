using System;
using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ARdomDash
{
    public class PathManager : MonoBehaviour
    {
        // Events
        public static event Action OnPathReady;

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

        [Tooltip("Hole cell prefab")]
        [SerializeField]
        private GameObject _holeCellPrefab;

        [Tooltip("Bomb prefab")]
        [SerializeField]
        private GameObject _bombPrefab;

        [Tooltip("Swiper roll prefab")]
        [SerializeField]
        private GameObject _swiperRollPrefab;

        [Tooltip("Yellow diamond prefab")]
        [SerializeField]
        private GameObject _yellowDiamond;

        [Tooltip("Green diamond prefab")]
        [SerializeField]
        private GameObject _greenDiamond;

        // Scriptable objects
        private SessionSettings _session;

        // Other fields
        private Queue<GameObject> _allCells = new Queue<GameObject>();
        private PathGenerator _pathGen;
        private RewardJukebox _rewardJukebox;
        private ObstacleJukebox _obstacleJukebox;

        void OnEnable()
        {
            // Init events
            PlayerController.OnCellPassed += AddAndPop;
            GameManager.OnResetPath += ResetPath;
        }

        void OnDisable()
        {
            PlayerController.OnCellPassed -= AddAndPop;
            GameManager.OnResetPath -= ResetPath;
        }

        void Awake()
        {
            _session = Utils.LoadSession();
        }

        void Start()
        {   // Init jukebox
            _rewardJukebox = new RewardJukebox();
            _obstacleJukebox = new ObstacleJukebox();

            Debug.Log("A new plane was created");
            InitPath();
        }

        public void InitPath()
        {
            // Init path generator
            _pathGen = new PathGenerator();
            _pathGen.Start();
            _pathGen.Show(true);

            // Add initial cells
            float delay = 0f;
            foreach (Cell cell in _pathGen.VisibleCells)
            {
                // AddCell(cell);
                StartCoroutine(DelayedAddCell(delay, cell));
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
        public void AddCell(Cell cell, GameReward reward = GameReward.NONE, GameObstacle obstacle = GameObstacle.NONE)
        {
            string rewardPos = "RefpointOne";
            string obstaclePos = "RefpointThree";

            if (obstacle == GameObstacle.BOMB)
            {
                rewardPos = "RefpointTwo";
            }
            else if (obstacle == GameObstacle.SWIPER_ROLL)
            {
                obstaclePos = "RefpointFour";
            }

            if (reward == GameReward.SINGLE_POINT)
            {
                rewardPos = "RefpointTwo";
            }

            // Create cell game object
            GameObject cellObj;

            switch(cell.Code)
            {
                case CellCode.STRAIGHT:
                    cellObj = Instantiate(
                        obstacle == GameObstacle.HOLE ? _holeCellPrefab : _straightCellPrefab,
                        _path.transform
                    );
                    break;
                case CellCode.TURN_LEFT:
                    cellObj = Instantiate(_turnLeftCellPrefab, _path.transform);
                    break;
                case CellCode.TURN_RIGHT:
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

            // Show/hide waypoints
            if (_session.showExtras)
            {
                foreach (Transform child in cellObj.transform)
                {
                    if (child.gameObject.layer == Layers.WAYPOINT)
                    {
                        child.gameObject.GetComponent<Renderer>().enabled = true;
                    }
                }
            }

            // Rotate cell according to direction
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
            GameObject rewardObj;

            switch (reward)
            {
                case GameReward.NONE:
                    break;

                case GameReward.DOUBLE_POINT:
                    try
                    {
                        rewardObj  = Instantiate(_yellowDiamond, cellObj.GetNamedChild(rewardPos).transform);
                        
                        rewardObj.transform.localPosition = new Vector3(0f, 0f, 0f);
                        rewardObj.transform.localRotation = Quaternion.identity;
                        rewardObj.transform.localScale = new Vector3(0.15f, 0.15f, 0.15f);
                    }
                    catch
                    {
                        Debug.LogWarning($"Reward {reward} not added (safe)");
                    }

                    break;

                case GameReward.SINGLE_POINT:
                    try
                    {
                        rewardObj  = Instantiate(_greenDiamond, cellObj.GetNamedChild(rewardPos).transform);
                        
                        rewardObj.transform.localPosition = new Vector3(0f, 0f, 0f);
                        rewardObj.transform.localRotation = Quaternion.identity;
                        rewardObj.transform.localScale = new Vector3(0.15f, 0.15f, 0.15f);
                    }
                    catch
                    {
                        Debug.LogWarning($"Reward {reward} not added (safe)");
                    }
                    break;

                default:
                    Debug.LogError($"Unexpected reward type: {reward}");
                    break;
            }

            // Add obstacle
            GameObject obstacleObj;

            switch (obstacle)
            {
                case GameObstacle.NONE:
                    break;

                case GameObstacle.HOLE:
                    // Hole is already represented by cell type
                    break;

                case GameObstacle.BOMB:
                    try
                    {
                        obstacleObj  = Instantiate(_bombPrefab, cellObj.GetNamedChild(obstaclePos).transform);
                        
                        obstacleObj.transform.localPosition = new Vector3(0f, 0f, 0f);
                        obstacleObj.transform.localRotation = Quaternion.identity;
                        obstacleObj.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                    }
                    catch
                    {
                        Debug.Log($"Obstacle {obstacle} not added (safe)");
                    }
                    break;

                case GameObstacle.SWIPER_ROLL:
                    try
                    {
                        obstacleObj  = Instantiate(_swiperRollPrefab, cellObj.GetNamedChild(obstaclePos).transform);
                        
                        obstacleObj.transform.localPosition = new Vector3(0f, 0f, 0f);
                        obstacleObj.transform.localRotation = Quaternion.identity;
                        obstacleObj.transform.localScale = new Vector3(1f, 1f, 1f);
                    }
                    catch
                    {
                        Debug.LogWarning($"Obstacle {obstacle} not added (safe)");
                    }
                    break;

                default:
                    Debug.LogError($"Unexpected obstacle type: {obstacle}");
                    break;
            }

            _allCells.Enqueue(cellObj);
        }

        private IEnumerator DelayedAddCell(float delay, Cell cell)
        {
            yield return new WaitForSeconds(delay);
            AddCell(cell);
            OnPathReady?.Invoke();
        }

        public void AddAndPop()
        {
            AddCell(_pathGen.NewCell(),_rewardJukebox.Next(), _obstacleJukebox.Next());
            PopTailCell();
        }

        public void PopTailCell(float delay = 0.5f)
        {
            GameObject tailCell = _allCells.Dequeue();
            Destroy(tailCell, delay);
        }


    }
}