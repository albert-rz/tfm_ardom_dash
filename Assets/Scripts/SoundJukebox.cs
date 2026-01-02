using TMPro;
using UnityEngine;

namespace ARdomDash
{
    public enum GameSound
    {
        BOMB_EXPLOSION,
        GLASS_CLING,
        JUMP_LAND,
        METAL_CLING,
        SCREAM,
        STEP,
        SWIPER_ROLL,
        WATER_SPLASH,
    }

    // Sounds
    public class SoundJukebox : MonoBehaviour
    {
        public static SoundJukebox Instance;

        // Scriptable objects
        private SessionSettings _session;

        private AudioSource _sfx;

        // Sound clips
        private AudioClip _bomb;
        private AudioClip _glassCling;
        private AudioClip _jumpLand;
        private AudioClip _metalCling;
        private AudioClip _scream;
        private AudioClip _step;
        private AudioClip _swiperRoll;
        private AudioClip _waterSplash;
        

        void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Load settings
            _session = Utils.LoadSession();

            // Init sounds
            _sfx = gameObject.AddComponent<AudioSource>();

            // Load clips
            _bomb = Resources.Load<AudioClip>("Music/Explosion");
            _glassCling = Resources.Load<AudioClip>("Music/GlassCling");
            _jumpLand = Resources.Load<AudioClip>("Music/JumpLanding");
            _metalCling = Resources.Load<AudioClip>("Music/MetalCling");
            _scream = Resources.Load<AudioClip>("Music/Scream");
            _step = Resources.Load<AudioClip>("Music/Step");
            _swiperRoll = Resources.Load<AudioClip>("Music/Boing");
            _waterSplash = Resources.Load<AudioClip>("Music/WaterSplash");
        }

        public void PlaySound(GameSound sound)
        {
            if (!_session.sfxEnabled)
            {
                return;
            }
            
            switch (sound)
            {
                case GameSound.BOMB_EXPLOSION:
                    _sfx.PlayOneShot(_bomb, 0.7f);
                    break;

                case GameSound.GLASS_CLING:
                    _sfx.PlayOneShot(_glassCling, 0.1f);
                    break;

                case GameSound.JUMP_LAND:
                    _sfx.PlayOneShot(_jumpLand, 0.5f);
                    break;

                case GameSound.METAL_CLING:
                    _sfx.PlayOneShot(_metalCling, 0.8f);
                    break;

                case GameSound.SCREAM:
                    _sfx.PlayOneShot(_scream, 0.7f);
                    break;

                case GameSound.STEP:
                    _sfx.PlayOneShot(_step, 0.4f);
                    break;

                case GameSound.SWIPER_ROLL:
                    _sfx.PlayOneShot(_swiperRoll, 0.6f);
                    break;

                case GameSound.WATER_SPLASH:
                    _sfx.PlayOneShot(_waterSplash, 0.6f);
                    break;

                default:
                    Debug.LogError("Unexpected sound value for sound playback");
                    break;
            }
        }
    }
}
