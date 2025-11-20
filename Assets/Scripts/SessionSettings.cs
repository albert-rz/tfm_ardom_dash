using UnityEngine;

namespace ARdomDash
{
    public enum SessionState
    {
        Init,
        Scanning,
        Countdown,
        Playing,
    }

    [CreateAssetMenu(fileName = "SessionSettings", menuName = "Scriptable Objects/SessionSetings")]
    public class SessionSettings : ScriptableObject
    {
        public bool musicEnabled;

        public bool sfxEnabled;

        public bool debugMode;

        public bool planeActive;

        public SessionState state;

        private void OnEnable()
        {
            musicEnabled = true;
            sfxEnabled = true;
            debugMode = true;
            planeActive = false;
            state = SessionState.Init;
        }
    }
}
