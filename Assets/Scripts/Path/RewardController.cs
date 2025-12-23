using UnityEngine;

namespace ARdomDash
{
    public class RewardController : MonoBehaviour
    {
        private Vector3 _rotSpeed = new Vector3(0f, 90f, 0f);

        void Start()
        {
            
        }
        void Update()
        {
            transform.Rotate(_rotSpeed * Time.deltaTime);
        }

        public void Collect()
        {
            Destroy(gameObject);
        }
    }   
}
