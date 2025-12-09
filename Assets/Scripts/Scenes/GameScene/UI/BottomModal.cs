using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

namespace ARdomDash
{
    public class BottomModal : MonoBehaviour
    {
        // Serialized fields
        [Header("Subscriptable Objects")]
        [Tooltip("Reference to session settings")]
        [SerializeField]
        private SessionSettings _session;

        [Header("References")]
        [SerializeField]
        [Tooltip("The object spawner component in charge of spawning new objects")]
        ObjectSpawner _objectSpawner;

        [SerializeField]
        [Tooltip("The plane manager in the AR demo scene")]
        ARPlaneManager _planeManager;

        [Header("UI References")]
        [Tooltip("Reference to modal")]
        [SerializeField]
        private GameObject _modal;
        
        [Tooltip("Reference to play button")]
        [SerializeField]
        private Button _playButton;

        [Tooltip("Reference to delete button")]
        [SerializeField]
        private Button _deleteButton;

        // Other attributes
        private bool _visible;


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _modal.SetActive(false);
            _visible = false;

            _playButton.onClick.AddListener(StartPlaying);
            _deleteButton.onClick.AddListener(ClearAllObjects);
        }

        // Update is called once per frame
        void Update()
        {
            if (_session.state != SessionState.Scanning)
            {
                _modal.SetActive(false);
                _visible = false;

                return;
            }

            if (_session.planeActive && !_visible)
            {
                Debug.Log("Showing bottom modal");
                _modal.SetActive(true);
                _visible = true;
            }
            else if (!_session.planeActive)
            {
                _modal.SetActive(false);
                _visible = false;
            }
        }

        private void StartPlaying()
        {
            Debug.Log("Play button pressed - Start playing!");

            // Disable plane detection and hide existing planes
            _planeManager.enabled = false;
            foreach (var plane in _planeManager.trackables)
            {
                plane.gameObject.SetActive(false);
            }

            // Start countdownd to play!
            _session.state = SessionState.InitCountdown;
        }

        /// <summary>
        /// Clear all created objects in the scene.
        /// </summary>
        public void ClearAllObjects()
        {
            foreach (Transform child in _objectSpawner.transform)
            {
                Destroy(child.gameObject);
            }
        }
    }
}
