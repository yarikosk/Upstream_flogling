using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Splines;

public class FrogMovementController : MonoBehaviour
{
    [SerializeField] private float _jumpDuration;
    [SerializeField] private float _maxJumpHeight;

    private FrogInputController _frogInputController;
    private CharacterController _controller;

    private bool _isJumping;
    [SerializeField] private bool _inPlatform;

    private Vector3 _startPosition;
    private Vector3 _targetPosition;
    private float _jumpProgress;

    private GameObject _currentPlatform =null;

    void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _frogInputController = GetComponent<FrogInputController>();
        _frogInputController.OnJumpInput += Jump;
    }

    void Update()
    {
        if (_isJumping)
        {
            JumpUpdate();
        }
        else if (_inPlatform)
        {
            FollowPlatformUpdate();
        }
        else{ 
            
        }
    }

    private void Jump(Vector3 inputVector) {
        _isJumping = true;
        _inPlatform = false;
        _currentPlatform = null;
        _startPosition = transform.position;
        _targetPosition = transform.position + inputVector;
        _targetPosition.y -= 0.5f;
        _jumpProgress = 0;
        transform.rotation = Quaternion.LookRotation(inputVector);
    }

    private void JumpUpdate() {
        _jumpProgress += Time.deltaTime / _jumpDuration;
        if (_jumpProgress >= 1)
        {
            _controller.Move(_targetPosition - transform.position);
            _isJumping = false;
            if (_inPlatform)
            {
                _frogInputController.canJump = true;
            }
            return;
        }

        // Ћинейна€ интерпол€ци€ между начальной и конечной точкой (без высоты)
        Vector3 newPosition = Vector3.Lerp(_startPosition, _targetPosition, _jumpProgress);
        // ѕараболическа€ крива€ дл€ высоты
        newPosition.y += 4 * _maxJumpHeight * _jumpProgress * (1 - _jumpProgress);

        Vector3 moveDelta = newPosition - transform.position;
        _controller.Move(moveDelta);
    }

    private void FollowPlatformUpdate() {
        _targetPosition = _currentPlatform.transform.position;
        Vector3 moveDelta = _targetPosition - _startPosition;
        _controller.Move(moveDelta);
        _startPosition = _targetPosition;
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.collider.CompareTag("Platform"))
        {
            _currentPlatform = hit.collider.gameObject;
            _startPosition = _currentPlatform.transform.position;
            _inPlatform = true;
            //_frogInputController.canJump = true;
        }

    }
}
