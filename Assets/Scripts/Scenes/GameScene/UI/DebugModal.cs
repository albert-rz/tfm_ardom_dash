using TMPro;
using UnityEngine;

namespace ARdomDash
{
    public class DebugModal : MonoBehaviour
    {
        // Serialized fields
        [Header("References")]
        [Tooltip("Reference to FPS text")]
        [SerializeField]
        private TextMeshProUGUI _fpsText;

        [Tooltip("Reference to session text")]
        [SerializeField]
        private TextMeshProUGUI _sessionText;

        [Tooltip("Reference to plane active text")]
        [SerializeField]
        private TextMeshProUGUI _planeActiveText;

        [Tooltip("Reference to player state text")]
        [SerializeField]
        private TextMeshProUGUI _playerStateText;

        [Tooltip("Referene to grounded text")]
        [SerializeField]
        private TextMeshProUGUI _groundedText;

        [Tooltip("Reference to show extras text")]
        [SerializeField]
        private TextMeshProUGUI _showExtrasText;

        [Tooltip("Reference to music enabled text")]
        [SerializeField]
        private TextMeshProUGUI _musicEnabledText;

        [Tooltip("Reference to sfx enabled text")]
        [SerializeField]
        private TextMeshProUGUI _sfxEnabledText;

        // Scriptable objects
        private SessionSettings _session;
        private PlayerSettings _player;

        void Awake()
        {
            _session = Utils.LoadSession();
            _player = Utils.LoadPlayerSettings();
        }

        void Update()
        {
            _fpsText.text = $"FPS: {_session.fps:F0}";
            _sessionText.text = $"Session: {_session.state}";
            _planeActiveText.text = $"Plane active: {_session.planeActive}";
            _playerStateText.text = $"Player: {_player.state}";
            _groundedText.text = $"Grounded: {_player.grounded}";
            _showExtrasText.text = $"Show extras: {_session.showExtras}";
            _musicEnabledText.text = $"Music enabled: {_session.musicEnabled}";
            _sfxEnabledText.text = $"SFX enabled: {_session.sfxEnabled}";
        }
    }
}

