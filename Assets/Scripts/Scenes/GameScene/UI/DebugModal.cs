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

        [Tooltip("Reference to character state text")]
        [SerializeField]
        private TextMeshProUGUI _characterStateText;

        [Tooltip("Referene to grounded text")]
        [SerializeField]
        private TextMeshProUGUI _groundedText;

        [Tooltip("Reference to show extras text")]
        [SerializeField]
        private TextMeshProUGUI _showExtrasText;

        // Scriptable objects
        private SessionSettings _session;
        private CharacterSettings _character;

        void Awake()
        {
            _session = Utils.LoadSession();
            _character = Utils.LoadCharacter();
        }

        void Update()
        {
            _fpsText.text = $"FPS: {_session.fps:F0}";
            _sessionText.text = $"Session: {_session.state}";
            _planeActiveText.text = $"Plane active: {_session.planeActive}";
            _characterStateText.text = $"Character: {_character.state}";
            _groundedText.text = $"Grounded: {_character.grounded}";
            _showExtrasText.text = $"Show extras: {_session.showExtras}";
        }
    }
}

