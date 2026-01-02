using UnityEngine;

namespace ARdomDash
{
    public class BombController : MonoBehaviour
    {
        [Tooltip("Explosion effect prefab")]
        [SerializeField]
        private GameObject _explosionPrefab;

        void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag(Tags.PLAYER_OBSTACLE_COLLIDER))
            {
                GameObject expObj = Instantiate(_explosionPrefab, transform.position, Quaternion.identity);
                SoundJukebox.Instance.PlaySound(GameSound.BOMB_EXPLOSION);
                Destroy(expObj, 1f);

                Destroy(gameObject);
            }
        }
    }
}