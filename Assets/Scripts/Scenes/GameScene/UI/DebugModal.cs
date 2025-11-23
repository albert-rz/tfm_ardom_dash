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
        [Tooltip("Reference to session text")]
        [SerializeField]
        private TextMeshProUGUI _sessionText;

        [Tooltip("Reference to plane active text")]
        [SerializeField]
        private TextMeshProUGUI _planeActiveText;

        [Tooltip("Reference to character state text")]
        [SerializeField]
        private TextMeshProUGUI _characterStateText;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            
        }

        // Update is called once per frame
        void Update()
        {
            _sessionText.text = $"Session: {_session.state}";
            _planeActiveText.text = $"Plane active: {_session.planeActive}";
            _characterStateText.text = $"Character: {_character.state}";
        }
    }
}

