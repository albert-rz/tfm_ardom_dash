using UnityEngine;

namespace ARdomDash
{
    public enum PlayerState
    {
        Unknown,
        Dead,
        DyingForward,
        Falling,
        Jumping,
        Idle,
        Ready,
        Rolling,
        Running,
        SlowlyDyingForward,
        Stumbling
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

