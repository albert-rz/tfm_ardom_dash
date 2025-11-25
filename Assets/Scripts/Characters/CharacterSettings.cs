using UnityEngine;

namespace ARdomDash
{
    public enum CharacterState
    {
        Idle,
        Ready,
        Running,
        Jumping,
        Rolling,
        Falling
    }

    [CreateAssetMenu(fileName = "CharacterSettings", menuName = "Scriptable Objects/CharacterSettings")]
    public class CharacterSettings : ScriptableObject
    {
        public CharacterState state;

        public void Onable()
        {
            state = CharacterState.Idle;
        }
    }
}

