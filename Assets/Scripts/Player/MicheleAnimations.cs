using UnityEngine;

namespace ARdomDash
{
    public class MicheleAnimations : MonoBehaviour
    {
        // Private fields
        private PlayerController _controller;

        void Start()
        {
            _controller = gameObject.GetComponentInParent<PlayerController>();

            if (_controller == null)
            {
                Debug.LogError("Animator was not passed the reference to the controller it belongs to");
            }
        }

        public void OnDieForwardEnded()
        {
            Debug.Log("Dying forward animation ended!");
            _controller.OnDieForwardEnded();
        }

        public void OnJumpEnded()
        {
            Debug.Log("Jump animation ended!");
            _controller.OnJumpEnded();
        }

        public void OnRollEnded()
        {
            Debug.Log("Roll animation ended!");
            _controller.OnRollEnded();
        }

        public void OnDrown()
        {
            Debug.Log("Drown animation ended");
            _controller.OnDrown();
        }

        public void OnLeftStep()
        {
            SoundJukebox.Instance.PlaySound(GameSound.STEP);
        }

        public void OnRightStep()
        {
            SoundJukebox.Instance.PlaySound(GameSound.STEP);
        }

        public void OnJumpLand()
        {
            SoundJukebox.Instance.PlaySound(GameSound.JUMP_LAND);
        }

        public void OnScream()
        {
            SoundJukebox.Instance.PlaySound(GameSound.SCREAM);
        }

        public void OnWaterSplash()
        {
            SoundJukebox.Instance.PlaySound(GameSound.WATER_SPLASH);
        }

        public void OnStumbleEnd()
        {
            // That's something teeeeeeerrible to 
            _controller.OnStumbleEnd();
        }

        public void OnSlowlyDyingForwardEnded()
        {
            _controller.OnSlowlyDyingForwardEnded();
        }
    }
}
