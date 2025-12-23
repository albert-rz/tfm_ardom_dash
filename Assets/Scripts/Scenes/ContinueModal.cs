using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ARdomDash
{
    public class ContinueModal : MonoBehaviour
    {

        // Serialized fields
        [Header("References")]
        [Tooltip("Reference to modal")]
        [SerializeField]
        private GameObject _modal;

        // Scriptable objects
        private SessionSettings _session;

        void Awake()
        {
            _session = Utils.LoadSession();
        }

        void Start()
        {
            _modal.SetActive(false);
        }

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
