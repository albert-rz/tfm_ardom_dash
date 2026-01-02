using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ARdomDash
{
    public class MissionsManager : MonoBehaviour
    {
        // Serialize fields
        [SerializeField]
        private TextMeshProUGUI _resMission1;
        
        [SerializeField]
        private TextMeshProUGUI _resMission2;

        private SessionSettings _session;

        void Awake()
        {
            _session = Utils.LoadSession();
        }

        void Update()
        {
            if (_session.achievedMission1)
            {
                _resMission1.text = "Done";
            }

            if (_session.achievedMission2)
            {
                _resMission2.text = "Done";
            }
        }

        public void OnBack()
        {
            SceneManager.LoadScene("TitleScene");
        }
    }
}