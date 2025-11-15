using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

namespace ARdomDash
{
    public class SettingsManager : MonoBehaviour
    {
        public GameSettings settings;

        [Tooltip("The Options button to enable once the greeting prompt is dismissed.")]
        [SerializeField]
        Button _optionsButton;

        [Tooltip("The Options Modal object with to configure game settings.")]
        [SerializeField]
        GameObject _optionsModal;

        [Tooltip("Toogle-like button object to enable/disable music.")]
        [SerializeField]
        GameObject _musicToogleButton;

        // [SerializeField]
        // ToogleButton _mToogleButton;

        [Tooltip("Toogle-like button objectto enable/disable sound effects.")]
        [SerializeField]
        GameObject _effectsTootleButton;

        private void OnEnable()
        {
            _optionsButton.gameObject.SetActive(true);

            _optionsButton.onClick.AddListener(ShowHideOptionsModal);

            // _musicToogleButton.onClick.AddListener(
            //     () => {
            //         settings.musicEnabled = !settings.musicEnabled;
            //     }
            // );
            _musicToogleButton.GetComponent<Button>().onClick.AddListener(
                () => {
                    settings.musicEnabled = !settings.musicEnabled;
                    _musicToogleButton.GetComponentInChildren<Slider>().value = settings.musicEnabled ? 1 : 0;
                }
            );

            _effectsTootleButton.GetComponent<Button>().onClick.AddListener(
                () => {
                    settings.sfxEnabled = !settings.sfxEnabled;
                    _effectsTootleButton.GetComponentInChildren<Slider>().value = settings.sfxEnabled ? 1 : 0;
                }
            );

            // _mToogleButton.AddExternalAction(ToggleMusic);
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

        // private void ToggleMusic()
        // {
        //     // Modify settings
        //     settings.musicEnabled = !settings.musicEnabled;
        // }

        // private void ToggleSoundEffects()
        // {
        //     _gameManager.SoundEffectsEnabled = !_gameManager.SoundEffectsEnabled;
        // }
    }
}

