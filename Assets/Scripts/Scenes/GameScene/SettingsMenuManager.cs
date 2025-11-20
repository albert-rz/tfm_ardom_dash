using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

namespace ARdomDash
{
    public class SettingsMenuManager : MonoBehaviour
    {
        // Serialized fields
        [Header("Subscriptable Objects")]
        [Tooltip("Reference to session settings")]
        [SerializeField]
        private SessionSettings settings;

        [Header("UI References")]
        [Tooltip("The Options Modal object with to configure game settings")]
        [SerializeField]
        GameObject _optionsModal;
        
        [Tooltip("Reference to the options button")]
        [SerializeField]
        Button _optionsButton;

        [Tooltip("Toogle-like button object to enable/disable music")]
        [SerializeField]
        GameObject _musicToogleButton;

        [Tooltip("Toogle-like button objectto enable/disable sound effects")]
        [SerializeField]
        GameObject _effectsToogleButton;

        [Tooltip("Toogle-like button objectto enable/disable debug")]
        [SerializeField]
        GameObject _debugToogleButton;

        private Slider _musicSlider;
        private Slider _sfxSlider;
        private Slider _debugSlider;

        private void OnEnable()
        {
            _optionsButton.gameObject.SetActive(true);

            _optionsButton.onClick.AddListener(ShowHideOptionsModal);

            _musicToogleButton.GetComponent<Button>().onClick.AddListener(
                () => {
                    settings.musicEnabled = !settings.musicEnabled;
                    _musicSlider.value = settings.musicEnabled ? 1 : 0;
                }
            );

            _effectsToogleButton.GetComponent<Button>().onClick.AddListener(
                () => {
                    settings.sfxEnabled = !settings.sfxEnabled;
                    _sfxSlider.value = settings.sfxEnabled ? 1 : 0;
                }
            );

            _debugToogleButton.GetComponent<Button>().onClick.AddListener(
                () => {
                    settings.debugMode = !settings.debugMode;
                    _debugSlider.value = settings.debugMode ? 1 : 0;
                }
            );
        }

        private void Awake()
        {
            _musicSlider = _musicToogleButton.GetComponentInChildren<Slider>();
            _sfxSlider = _effectsToogleButton.GetComponentInChildren<Slider>();
            _debugSlider = _debugToogleButton.GetComponentInChildren<Slider>();

            // Initialize sliders based on settings
            _musicSlider.value = settings.musicEnabled ? 1 : 0;
            _sfxSlider.value = settings.sfxEnabled ? 1 : 0;
            _debugSlider.value = settings.debugMode ? 1 : 0;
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
    }
}

