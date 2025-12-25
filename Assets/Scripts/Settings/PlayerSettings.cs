using UnityEngine;

namespace ARdomDash
{
    public enum PlayerState
    {
        Unknown,
        Idle,
        Ready,
        Running,
        Jumping,
        Rolling,
        Falling,
        Dead,
    }

    [CreateAssetMenu(fileName = "PlayerSettings", menuName = "Scriptable Objects/PlayerSettings")]
    public class PlayerSettings : ScriptableObject
    {
        public PlayerState state;
        public bool grounded;

        void Awake()
        {
            state = PlayerState.Idle;
            grounded = false;
        }
    }
}

