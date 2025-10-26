using UnityEngine;
using TMPro;

namespace ARDomDash
{
    public class TitleSceneManager : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text buildInfo;
        private void Start()
        {
            // Initialize title scene elements here
            Debug.Log("Title Scene Initialized");

            buildInfo.text = $"{Application.version}";

            if (Constants.BuildId.Length > 0)
            {
                buildInfo.text += $" - {Constants.BuildId}";
            }

            // // Move to a new anchored position (relative to the parent)
            // RectTransform rect = buildInfo.GetComponent<RectTransform>();
            // rect.anchoredPosition = new Vector2(0f, 0 - Screen.height / 2 + 1000f);

            // Debug.Log(rect.anchoredPosition);
            // Debug.Log(Screen.height);
        }

        public void OnTap()
        {
            // Handle tap event to start the game
            Debug.Log("Screen Tapped - Starting Game");
        }
    }
}
