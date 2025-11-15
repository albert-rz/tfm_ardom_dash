using UnityEngine;

namespace ARdomDash
{
    [CreateAssetMenu(fileName = "GameSettings", menuName = "Scriptable Objects/GameSettings")]
    public class GameSettings : ScriptableObject
    {
        public bool musicEnabled = true;
        public bool sfxEnabled = true;
        public float musicVolume = 1f;
        public float sfxVolume = 1f;
    }
}
