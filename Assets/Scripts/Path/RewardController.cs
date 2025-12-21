using UnityEngine;

namespace ARdomDash
{
    public class RewardController : MonoBehaviour
    {
        private Vector3 _rotSpeed = new Vector3(0f, 90f, 0f);

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            
        }

        // Update is called once per frame
        void Update()
        {
            transform.Rotate(_rotSpeed * Time.deltaTime);
        }

        public void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.layer == Layers.CHARACTER)
            {
                Destroy(gameObject);
            }
        }
    }   
}
