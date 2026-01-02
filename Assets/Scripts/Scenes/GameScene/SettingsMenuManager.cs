using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

namespace ARdomDash
{
    public class SettingsMenuManager : MonoBehaviour
    {
        
       // Scriptable objects
        private SessionSettings _settings;

        // Serialized fields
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
                    _settings.musicEnabled = !_settings.musicEnabled;
                    _musicSlider.value = _settings.musicEnabled ? 1 : 0;
                }
            );

            _effectsToogleButton.GetComponent<Button>().onClick.AddListener(
                () => {
                    _settings.sfxEnabled = !_settings.sfxEnabled;
                    _sfxSlider.value = _settings.sfxEnabled ? 1 : 0;
                }
            );

            _debugToogleButton.GetComponent<Button>().onClick.AddListener(
                () => {
                    _settings.debugMode = !_settings.debugMode;
                    _debugSlider.value = _settings.debugMode ? 1 : 0;
                }
            );
        }

        private void Awake()
        {
            // Load settings
            _settings = Utils.LoadSession();

            _musicSlider = _musicToogleButton.GetComponentInChildren<Slider>();
            _sfxSlider = _effectsToogleButton.GetComponentInChildren<Slider>();
            _debugSlider = _debugToogleButton.GetComponentInChildren<Slider>();

            // Initialize sliders based on settings
            _musicSlider.value = _settings.musicEnabled ? 1 : 0;
            _sfxSlider.value = _settings.sfxEnabled ? 1 : 0;
            _debugSlider.value = _settings.debugMode ? 1 : 0;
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

            // Pause while showing options
            Time.timeScale = show ? 0f : 1f;
        }

        public void OnSfxChanged()
        {
            Debug.Log($"SFX enabled (Pre): {_settings.sfxEnabled}");
            _settings.sfxEnabled = !_settings.sfxEnabled;
            Debug.Log($"SFX enabled: {_settings.sfxEnabled}");
        }

        public void OnMusicChanged()
        {
            Debug.Log($"Music enabled (Pre): {_settings.musicEnabled}");
            _settings.musicEnabled = !_settings.musicEnabled;
            Debug.Log($"Music enabled: {_settings.musicEnabled}");
        }
    }
}

