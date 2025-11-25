using TMPro;
using UnityEngine;

namespace ARdomDash
{
    public class HUDModal : MonoBehaviour
    {
        // Serialized fields
        [Header("Subscriptable Objects")]
        [Tooltip("Reference to session settings")]
        [SerializeField]
        private SessionSettings _session;

        [Header("References")]
        [Tooltip("Reference to modal")]
        [SerializeField]
        private GameObject _modal;

        [Tooltip("Reference to meters text")]
        [SerializeField]
        private TextMeshProUGUI _metersText;

        [Tooltip("Reference to rewards text")]
        [SerializeField]
        private TextMeshProUGUI _rewardsText;

        private void Start()
        {
            if (_session == null)
            {
                Debug.LogError("SessionSettings reference is missing in HUDModal");
            }

            if (_modal == null)
            {
                Debug.LogError("Modal reference is missing in HUDModal");
            }

            if (_metersText == null)
            {
                Debug.LogError("Meters Text reference is missing in HUDModal");
            }

            if (_rewardsText == null)
            {
                Debug.LogError("Rewards Text reference is missing in HUDModal");
            }
        }
        private void Update()
        {
            if ((_session.state != SessionState.Playing) && (_session.state != SessionState.Countdown))
            {
                _modal.SetActive(false);
                return;
            }

            if (!_modal.activeSelf)
            {
                _modal.SetActive(true);
            }

            _metersText.text = $"{_session.meters:D6}";
            _rewardsText.text = $"{_session.rewards:D6}";
        }
    }
}