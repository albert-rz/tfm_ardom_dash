using System.Collections;
using TMPro;
using UnityEngine;

namespace ARdomDash
{
    public class CountdownManager : MonoBehaviour
    {
        // Serialized fields
        [Header("References")]
        [Tooltip("Reference to menu")]
        [SerializeField]
        private GameObject _modal;

        // Scriptable objects
        private SessionSettings _session;
        
        // Other attributes
        private bool _visible;

        private TextMeshProUGUI _text;

        void Awake()
        {
            _session = Utils.LoadSession();
        }

        void Start()
        {
            // Init attributes
            _modal.SetActive(false);
            _visible = false;

            _text = _modal.GetComponentInChildren<TextMeshProUGUI>();
            if (_text == null)
            {
                Debug.LogError("Could not retrieve text");
            }

            _text.text = "";
        }

        void Update()
        {
            if (_session.state != SessionState.Countdown)
            {
                _modal.SetActive(false);
                _visible = false;
                return;
            }
            
            if (!_visible)
            {
                _modal.SetActive(true);
                _visible = true;

                Debug.Log("Countdown modal is now visible");

                StartCoroutine(ChangeText("3", after: 0f));
                StartCoroutine(ChangeText("2", after: 1f));
                StartCoroutine(ChangeText("1", after: 2f));
                StartCoroutine(ChangeText("Go!", after: 3f));
                Invoke("StartPlaying", 4f);
            }
        }

        private IEnumerator ChangeText(string text, float after)
        {
            yield return new WaitForSeconds(after);
            _text.text = text;
        }

        private void StartPlaying()
        {
            _text.text = "";

            _modal.SetActive(false);
            _visible = false;
            
            _session.state = SessionState.InitPlaying;
        }
    }
}