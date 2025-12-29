using UnityEngine;

namespace ARdomDash
{
    public class BombController : MonoBehaviour
    {
        [Tooltip("Explosion effect prefab")]
        [SerializeField]
        private GameObject _explosionPrefab;

        // void OnCollisionEnter(Collision collision)
        // {
        //     Destroy(gameObject);
        // }


        void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag(Tags.PLAYER_OBSTACLE_COLLIDER))
            {
                GameObject expObj = Instantiate(_explosionPrefab, transform.position, Quaternion.identity);
                Destroy(expObj, 1f);

                Destroy(gameObject);
            }
        }
    }
}