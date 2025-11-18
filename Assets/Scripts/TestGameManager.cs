using ARdomDash;
using UnityEngine;

namespace ARdomDash
{
    public class TestGameManager : MonoBehaviour
    {
        [SerializeField]
        private SwipeDetector _swipeDetector;

        private void Update()
        {
            if (_swipeDetector.SwipeDir != SwipeDirection.None)
            {
                Debug.Log($"Detected Swipe: {_swipeDetector.SwipeDir}");
                _swipeDetector.ResetSwipe();
            }
        }
    }
}