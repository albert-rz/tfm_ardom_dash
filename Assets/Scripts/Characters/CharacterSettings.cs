using UnityEngine;

namespace ARdomDash
{
    public enum CharacterState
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

    [CreateAssetMenu(fileName = "CharacterSettings", menuName = "Scriptable Objects/CharacterSettings")]
    public class CharacterSettings : ScriptableObject
    {
        public CharacterState state;
        public bool grounded;

        public void Awake()
        {
            state = CharacterState.Idle;
            grounded = false;
        }
    }
}

