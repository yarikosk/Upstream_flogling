using UnityEngine;

public class FrogMovementController : MonoBehaviour
{
    [SerializeField] private float _jumpDuration;
    [SerializeField] private float _maxJumpHeight;

    private FrogInputController _frogInputController;
    private CharacterController _controller;

    private bool _isJumping;
    private Vector3 _startPosition;
    private Vector3 _targetPosition;
    private float _jumpProgress;

    void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _frogInputController = GetComponent<FrogInputController>();
        _frogInputController.OnJumpInput += Jump;
    }

    void Update()
    {
        if (_isJumping) {
            _jumpProgress += Time.deltaTime / _jumpDuration;
            if (_jumpProgress >= 1)
            {
                _controller.Move(_targetPosition - transform.position);
                _isJumping = false;
                return;
            }

            // Ћинейна€ интерпол€ци€ между начальной и конечной точкой (без высоты)
            Vector3 newPosition = Vector3.Lerp(_startPosition, _targetPosition, _jumpProgress);
            // ѕараболическа€ крива€ дл€ высоты
            newPosition.y += 4 * _maxJumpHeight * _jumpProgress * (1 - _jumpProgress);
          
            Vector3 moveDelta = newPosition - transform.position;
            _controller.Move(moveDelta);
        }
    }

    private void Jump(Vector3 inputVector) {
        _isJumping = true;
        _startPosition = transform.position;
        _targetPosition = transform.position + inputVector;
        _jumpProgress = 0;
        //»справить управление, сделав независимым от родительского поворота
        transform.rotation = Quaternion.LookRotation(inputVector);
    }
}
