using UnityEngine;

namespace ARdomDash
{
    [CreateAssetMenu(fileName = "GameSettings", menuName = "Scriptable Objects/GameSettings")]
    public class GameSettings : ScriptableObject
    {
        public bool musicEnabled;

        public bool sfxEnabled;

        public bool debugMode;
    }
}
