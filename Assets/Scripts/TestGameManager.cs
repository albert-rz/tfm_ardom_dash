using ARdomDash;
using UnityEngine;

namespace ARdomDash
{
    public class TestGameManager : MonoBehaviour
    {

        // Serialized fields
        [Header("Subscriptable Objects")]
        [Tooltip("Reference to session settings")]
        [SerializeField]
        private SessionSettings _session;

        private void Start()
        {
            Debug.Log("Deleting nasty object");
            Destroy(GameObject.Find("Interaction Affordance"));

            _session.planeActive = true;
            _session.state = SessionState.Countdown;
        }

    }
}