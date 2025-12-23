using UnityEngine;

namespace ARdomDash
{
    public class Utils
    {
        public static SessionSettings LoadSession()
        {
            return LoadConfig<SessionSettings>("SessionSettings");
        }

        public static CharacterSettings LoadCharacter()
        {
            return LoadConfig<CharacterSettings>("CharacterSettings");
        }

        public static T LoadConfig<T>(string path) where T : ScriptableObject
        {
            T settings = Resources.Load<T>(path) as T ?? throw new System.Exception($"Missing config: {path}");

            return settings;
        }
    }
}
