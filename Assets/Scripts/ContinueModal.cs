using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ARdomDash
{
    public class ContinueModal : MonoBehaviour
    {
        // Scriptable objects
        private SessionSettings _session;

        // Serialized fields
        [Header("References")]
        [Tooltip("Reference to modal")]
        [SerializeField]
        private GameObject _modal;

        public void OnEnable()
        {
            // Get settings
            _session = Resources.Load<SessionSettings>("SessionSettings");
            if (_session == null)
            {
                Debug.LogError("Session settings not found!");   
            }
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _modal.SetActive(false);
        }

        // Update is called once per frame
        void Update()
        {
            _modal.SetActive(_session.state == SessionState.Continue);
        }

        public void OnYes()
        {
            Debug.Log("Yes, continue");
            _session.state = SessionState.Reset;
        }

        public void OnNo()
        {
            Debug.Log("No, do not continue");
            SceneManager.LoadScene("TitleScene");
        }
    }
}
