using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ARdomDash
{
    public class TitleSceneManager : MonoBehaviour
    {
        // Serialized fields
        [Header("References")]
        [SerializeField]
        private TMP_Text _buildInfo;

        [SerializeField]
        private TMP_Text _tapToPlayText;

        [SerializeField]
        private Image _effectSquare;

        // Scriptable objects
        private SessionSettings _session;

        // Effect related attributes
        float effectStartX = 0f;
        float effectStopX = 0f;
        float effectStartTime = 0f;

        private void Awake()
        {
            _session = Utils.LoadSession();
            
            // Some checks
            if (_effectSquare == null)
            {
                Debug.LogError("Square not found!");
                return;
            }

            if (_tapToPlayText == null)
            {
                Debug.LogError("Tap to Play text not found!");
                return;
            }
            
            _effectSquare.gameObject.SetActive(false);
        }

        void Start()
        {
            // Initialize title scene elements here
            Debug.Log("Title Scene Initialized");

            // Set build info
            _buildInfo.text = $"{Application.version}";

            if (Constants.BUILD_ID.Length > 0)
            {
                _buildInfo.text += $" - {Constants.BUILD_ID}";
            }

            // Update attributes
            effectStartX = _effectSquare.rectTransform.anchoredPosition.x;
            effectStopX = effectStartX + _tapToPlayText.rectTransform.rect.width - _effectSquare.rectTransform.rect.width;
            effectStartTime = Time.time;
        }

        void Update()
        {
            // Update effect

            // The follwoing line returns a value between 0 and 1
            float elapsed = Time.time - effectStartTime;
            float t = (Mathf.Cos(elapsed * 1f + (float)Math.PI) + 1f) / 2f;
            float x = Mathf.Lerp(effectStartX, effectStopX, t);

            // Debug.Log($"effectStartTime: {effectStartTime} elapsed: {elapsed} t: {t}, x: {x} startX: {effectStartX} stopX: {effectStopX} width: {tapToPlayText.rectTransform.rect.width}");

            _effectSquare.rectTransform.anchoredPosition = new Vector2(x, _effectSquare.rectTransform.anchoredPosition.y);
            _effectSquare.gameObject.SetActive(true);
        }

        public void OnTap()
        {
            // Handle tap event to start the game
            Debug.Log("Screen Tapped - Starting Game");

            #if UNITY_EDITOR
            SceneManager.LoadScene("TestScene");
            #else
            SceneManager.LoadScene("GameScene");
            #endif
        }

        public void OnMissions()
        {
            SceneManager.LoadScene("MissionsScene");
        }
    }
}
