using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace ARdomDash
{
    public class ToogleButton : MonoBehaviour
    {
        private Button _button;

        private Slider _slider;

        private void Awake()
        {
            _button = gameObject.GetComponent<Button>();
            _slider = gameObject.GetComponent<Slider>();
        }

        // Start is called once before the first execution of Update after 
        // the MonoBehaviour is created
        void Start()
        {
            
        }

        // Update is called once per frame
        void Update()
        {
            
        }
        public void AddExternalAction(UnityEngine.Events.UnityAction action)
        {
            // Add listener addition here
            _button.onClick.AddListener(action);
        }
    }
}