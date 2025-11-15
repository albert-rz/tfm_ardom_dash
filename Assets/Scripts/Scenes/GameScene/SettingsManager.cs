using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

namespace ARdomDash
{
    public class SettingsManager : MonoBehaviour
    {
        [Tooltip("Reference to the GameManager.")]
        [SerializeField]
        GameManager _gameManager;

        [Tooltip("The Options button to enable once the greeting prompt is dismissed.")]
        [SerializeField]
        Button _optionsButton;

        [Tooltip("The Options Modal object with to configure game settings.")]
        [SerializeField]
        GameObject _optionsModal;

        // [Tooltip("Toogle-like button to enable/disable music.")]
        // [SerializeField]
        // Button _musicToogleButton;

        [SerializeField]
        ToogleButton _mToogleButton;

        [Tooltip("Toogle-like button to enable/disable sound effects.")]
        [SerializeField]
        Button _effectsTootleButton;

        private void OnEnable()
        {
            _optionsButton.gameObject.SetActive(true);

            _optionsButton.onClick.AddListener(ShowHideOptionsModal);
            // _musicToogleButton.onClick.AddListener(ToggleMusic);
            _effectsTootleButton.onClick.AddListener(ToggleSoundEffects);

            _mToogleButton.AddExternalAction(ToggleMusic);
        }

        private void ShowHideOptionsModal()
        {
            if (!_optionsModal)
            {
                Debug.LogWarning("Options Modal GameObject is not assigned.");
                return;
            }

            bool show = !_optionsModal.activeSelf;

            _optionsModal.SetActive(show);
        }

        private void ToggleMusic()
        {
            // Modify game manager setting
            _gameManager.MusicEnabled = !_gameManager.MusicEnabled;

            // Update visual state
        }

        private void ToggleSoundEffects()
        {
            _gameManager.SoundEffectsEnabled = !_gameManager.SoundEffectsEnabled;
        }
    }
}

