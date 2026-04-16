using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Splines;

public class FrogMovementController : MonoBehaviour
{
    [Header("Jump settings")]
    [SerializeField] private float _jumpDuration;
    [SerializeField] private float _maxJumpHeight;
    [SerializeField] private float _speedLastFall;
    private Vector3 _startPosition;
    private Vector3 _targetPosition;
    private float _jumpProgress;
    private GameObject _currentPlatform = null;

    [Header("Swim settings")]
    [SerializeField] private float _swimSpeed;
    [SerializeField] private SplineContainer _splineContainer;
    private Spline _spline;
    private Vector3 _splineOffset;
    private float _currentT;

    private FrogInputController _frogInputController;
    private CharacterController _controller;

    private bool _isJumping;
    private bool _isSwimming;
    private bool _inPlatform;

    public bool IsJumping
    {
        get => _isJumping;
        private set => _isJumping = value; 
    }

    public bool IsSwimming
    {
        get => _isSwimming;
        private set => _isSwimming = value;
    }

    public bool InPlatform
    {
        get => _inPlatform;
        private set => _inPlatform = value;
    }

    [Header("Layers")]
    [SerializeField] private LayerMask _platformLayer;
    [SerializeField] private LayerMask _waterLayer;

    private Animator _animator;
    void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _frogInputController = GetComponent<FrogInputController>();
        _frogInputController.OnJumpInput += StartJump;
        _spline = _splineContainer.Spline;
        _animator = GetComponent<Animator>();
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
        else if (_isSwimming){
            SwimUpdate();
        }
    }

    private void StartJump(Vector3 inputVector) {
        _isJumping = true;
        _inPlatform = false;
        _isSwimming = false;
        _currentPlatform = null;
        _startPosition = transform.position;
        _targetPosition = transform.position + inputVector;
        _jumpProgress = 0;
        Quaternion seeRotation = Quaternion.LookRotation(inputVector);
        transform.eulerAngles = new Vector3(0, seeRotation.eulerAngles.y, 0);
        _animator.SetTrigger("Jump");
    }

    private void JumpUpdate() {
        _jumpProgress += Time.deltaTime / _jumpDuration;
        if (_jumpProgress >= 1)
        {
            _targetPosition.y -= _speedLastFall * Time.deltaTime;
            _controller.Move(_targetPosition - transform.position);
            if (_inPlatform)
            {
                _isJumping = false;
                _frogInputController.canJump = true;
            }
            else if (_isSwimming) {
                _isJumping = false;
            }
            return;
        }

        Vector3 newPosition = Vector3.Lerp(_startPosition, _targetPosition, _jumpProgress);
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

    private void StartSwim() {
        _isSwimming = true;
        _inPlatform = false;
        Vector3 localPos = _splineContainer.transform.InverseTransformPoint(transform.position);
        SplineUtility.GetNearestPoint(_spline, localPos, out float3 nearestPoint, out float nearestT);
        _splineOffset = transform.position - _splineContainer.transform.TransformPoint(nearestPoint);
        _currentT = nearestT;
    }

    private void SwimUpdate()
    {
        _currentT = Mathf.Clamp01(_currentT + _swimSpeed * Time.deltaTime / _spline.GetLength());
        float3 pointOnSpline = SplineUtility.EvaluatePosition(_spline, _currentT);
        transform.position = _splineContainer.transform.TransformPoint(pointOnSpline) + _splineOffset;
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
       if (((1 << hit.collider.gameObject.layer) & _platformLayer.value) != 0 && !_inPlatform)
        {
            _currentPlatform = hit.collider.gameObject;
            _startPosition = _currentPlatform.transform.position;
            _inPlatform = true;
            _isSwimming = false;
        }
        else if (((1 << hit.collider.gameObject.layer) & _waterLayer.value) != 0) {
            StartSwim();
        }

    }
}
