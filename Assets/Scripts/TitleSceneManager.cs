using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ARDomDash
{
    public class TitleSceneManager : MonoBehaviour
    {
        // References
        [SerializeField]
        private TMP_Text buildInfo;

        [SerializeField]
        private TMP_Text tapToPlayText;

        [SerializeField]
        private Image effectSquare;

        // Effect related attributes
        float effectStartX = 0f;
        float effectStopX = 0f;
        float effectStartTime = 0f;

        private void Awake()
        {
            // Some checks
            if (effectSquare == null)
            {
                Debug.LogError("Square not found!");
                return;
            }

            if (tapToPlayText == null)
            {
                Debug.LogError("Tap to Play text not found!");
                return;
            }
            
            effectSquare.gameObject.SetActive(false);
        }

        private void Start()
        {
            // Initialize title scene elements here
            Debug.Log("Title Scene Initialized");

            // Set build info
            buildInfo.text = $"{Application.version}";

            if (Constants.BuildId.Length > 0)
            {
                buildInfo.text += $" - {Constants.BuildId}";
            }

            // Update attributes
            effectStartX = effectSquare.rectTransform.anchoredPosition.x;
            effectStopX = effectStartX + tapToPlayText.rectTransform.rect.width - effectSquare.rectTransform.rect.width;
            effectStartTime = Time.time;
        }

        public void Update()
        {
            // Update effect

            // The follwoing line returns a value between 0 and 1
            float elapsed = Time.time - effectStartTime;
            float t = (Mathf.Cos(elapsed * 1f + (float)Math.PI) + 1f) / 2f;
            float x = Mathf.Lerp(effectStartX, effectStopX, t);

            // Debug.Log($"effectStartTime: {effectStartTime} elapsed: {elapsed} t: {t}, x: {x} startX: {effectStartX} stopX: {effectStopX} width: {tapToPlayText.rectTransform.rect.width}");

            effectSquare.rectTransform.anchoredPosition = new Vector2(x, effectSquare.rectTransform.anchoredPosition.y);
            effectSquare.gameObject.SetActive(true);
        }

        public void OnTap()
        {
            // Handle tap event to start the game
            Debug.Log("Screen Tapped - Starting Game");

            SceneManager.LoadScene("GameScene");
        }
    }
}
