using UnityEngine;

namespace ARdomDash
{
    public enum SessionState
    {
        Unknown,
        Init,
        Scanning,
        InitCountdown,
        Countdown,
        InitPlaying,
        Playing,
        Continue,
        Reset,
    }

    [CreateAssetMenu(fileName = "SessionSettings", menuName = "Scriptable Objects/SessionSetings")]
    public class SessionSettings : ScriptableObject
    {
        public float fps;
        public bool musicEnabled;

        public bool sfxEnabled;

        public bool debugMode;

        public bool planeActive;

        public SessionState state;

        public bool showExtras;

        public int meters;
        public int rewards;

        private void OnEnable()
        {
            fps = 60f;
            musicEnabled = true;
            sfxEnabled = true;
            debugMode = true;
            planeActive = false;
            state = SessionState.Init;
            showExtras = false;
            meters = 0;
            rewards = 0;
        }
    }
}
