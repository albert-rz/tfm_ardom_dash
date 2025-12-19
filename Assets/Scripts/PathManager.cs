using System;
using System.Collections;
using System.Collections.Generic;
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

        // Private attributes
        private Queue<GameObject> _allCells = new Queue<GameObject>();
        private PathGenerator _pathGen;

        public void OnEnable()
        {
            // Init events
            ARdomDashCharacterController.OnCellPassed += AddAndPop;
            GameManager.OnResetPath += ResetPath;
        }

        public void OnDisable()
        {
            ARdomDashCharacterController.OnCellPassed -= AddAndPop;
            GameManager.OnResetPath -= ResetPath;
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            Debug.Log("A new plane was created");
            InitPath();
        }

        // Update is called once per frame
        void Update()
        {
        }

        public void InitPath()
        {
            // Initialize path generator
            _pathGen = new PathGenerator();
            _pathGen.Start();
            _pathGen.Show(true);

            float delay = 0f;
            foreach (Cell cell in _pathGen.VisibleCells)
            {
                // AddCell(cell);
                StartCoroutine(DelayedAddCell(cell, delay));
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

            obj.transform.parent = _path.transform;

            int center = _pathGen.SIZE / 2;
            float x = (cell.Col - center) * 0.4f;
            float y = (center - cell.Row) * 0.4f;

            obj.transform.localPosition = new Vector3(x, 0f, y);
            obj.transform.localRotation = Quaternion.identity;
            obj.transform.localScale = new Vector3(1f, 1f, 1f);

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

        private IEnumerator DelayedAddCell(Cell cell, float delay)
        {
            yield return new WaitForSeconds(delay);
            AddCell(cell);
        }

        public void AddAndPop()
        {
            AddCell(_pathGen.NewCell());
            PopTailCell();
        }

        public void PopTailCell(float delay = 0.5f)
        {
            GameObject tailCell = _allCells.Dequeue();
            Destroy(tailCell, delay);
            // StartCoroutine(FadeOut(tailCell, 0.5f)); 
        }

        IEnumerator FadeOut(GameObject obj, float duration)
        {
            float t = 0f;

            Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();

            while (t < duration)
            {
                t += Time.deltaTime;
                // float alpha = Mathf.Lerp(1f, 0f, t / duration);
                float alpha = Mathf.SmoothStep(1f, 0f, t / duration);

                foreach (var renderer in renderers)
                {
                    Color color = renderer.material.color;
                    color.a = alpha;
                    renderer.material.color = color;
                }

                yield return null;
            }

            Destroy(obj);
        }
    }
}