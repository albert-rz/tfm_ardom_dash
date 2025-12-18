using TMPro;
using UnityEngine;

namespace ARdomDash
{
    public class DebugModal : MonoBehaviour
    {
        // Serialized fields
        [Header("Subscriptable Objects")]
        [Tooltip("Reference to session settings")]
        [SerializeField]
        private SessionSettings _session;

        [Tooltip("Reference to character settings")]
        [SerializeField]
        private CharacterSettings _character;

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

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (_session == null)
            {
                Debug.LogError("SessionSettings reference is missing in DebugModal");
            }

            if (_character == null)
            {
                Debug.LogError("CharacterSettings reference is missing in DebugModal");
            }

            if (_fpsText == null)
            {
                Debug.LogError("FPS Text reference is missing in DebugModal");
            }

            if (_sessionText == null)
            {
                Debug.LogError("Session Text reference is missing in DebugModal");
            }

            if (_planeActiveText == null)
            {
                Debug.LogError("Plane Active Text reference is missing in DebugModal");
            }

            if (_groundedText == null)
            {
                Debug.LogError("Grounded Text reference is missing in DebugModal");
            }
        }

        // Update is called once per frame
        void Update()
        {
            _fpsText.text = $"FPS: {_session.fps:F0}";
            _sessionText.text = $"Session: {_session.state}";
            _planeActiveText.text = $"Plane active: {_session.planeActive}";
            _characterStateText.text = $"Character: {_character.state}";
            _groundedText.text = $"Grounded: {_character.grounded}";
        }
    }
}

