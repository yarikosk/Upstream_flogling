using UnityEngine;

public class SavePointTrigger : MonoBehaviour
{
    [SerializeField] private Transform _point;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && other.gameObject.GetComponent<FrogInputController>()) {
            other.gameObject.GetComponent<FrogInputController>().JumpToPoint(_point.position);
        }
    }
}
