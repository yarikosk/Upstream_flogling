using UnityEngine;

public class SavePointTrigger : MonoBehaviour
{
    [SerializeField] private Transform _point;
    [SerializeField] private bool _anyState;
    [SerializeField] private bool _swimming;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && other.gameObject.GetComponent<FrogInputController>()) {
            if (_anyState) { SaveFrog(other); }
            else if (_swimming && other.gameObject.GetComponent<FrogMovementController>().IsSwimming) { SaveFrog(other); }
        }
    }

    private void SaveFrog(Collider frog) {
        frog.gameObject.GetComponent<FrogInputController>().JumpToPoint(_point.position);
    }
}
