using System;
using UnityEngine;

namespace ARdomDash
{
    public class SwiperRollController : MonoBehaviour
    {
        private Transform _pivotPoint;

        private float _rotationSpeed = 180f; // degrees per second
        private bool _isRotating = false;
        private Quaternion _targetRotation;

        void Awake()
        {
            _pivotPoint = transform.Find("PivotPoint");
            
            if (_pivotPoint == null)
            {
                Debug.LogError("PivotPoint not found in SwiperRoll");
            }
        }

        void Start()
        {
            _targetRotation = _pivotPoint.rotation * Quaternion.Euler(0, -90, 0);
        }

        void Update()
        {
            if (_isRotating)
            {
                _pivotPoint.rotation = Quaternion.RotateTowards(
                    _pivotPoint.rotation,
                    _targetRotation,
                    _rotationSpeed * Time.deltaTime
                );

                // Stop when close enough
                if (Quaternion.Angle(_pivotPoint.rotation, _targetRotation) < 0.1f)
                {
                    _pivotPoint.rotation = _targetRotation;
                    _isRotating = false;
                }

                // _rotationSpeed -= Math.Max(10f, _rotationSpeed - 1f);
            }
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(Tags.PLAYER_OBSTACLE_COLLIDER))
            {
                Debug.Log("SwiperRoll hit by Player");
                _isRotating = true;
            }
        }
    }
}
