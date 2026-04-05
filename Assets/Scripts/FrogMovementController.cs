using UnityEngine;

public class FrogMovementController : MonoBehaviour
{
    [SerializeField] private float _jumpSpeed;
    [SerializeField] private float _jumpMaxRadius;
    [SerializeField] private float _jumpMinRadius;

    private FrogInputController _frogInputController;

    void Awake()
    {
        _frogInputController = GetComponent<FrogInputController>();
        _frogInputController.OnJumpInput += Jump;
    }

    void Update()
    {
        
    }

    private void Jump(Vector3 inputVector) { 
        
    }
}
