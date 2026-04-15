using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

public class CameraMovement : MonoBehaviour
{
    [Header("Follow frog Settings")]
    [SerializeField] private SplineContainer _camSpline;
    [SerializeField] private GameObject _target;
    [SerializeField] private float _followDistance = 3f;

    private float _currentT;

    [Header("Look at icebearg Settings")]
    [SerializeField] private Vector3 _icebeargRacursPos = new Vector3(-1003.1f, 26.7f, -775.5f);
    [SerializeField] private Vector3 _icebeargRacursRot = new Vector3(-9.35f, 345.01f, -0.059f);
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _lookDuration = 3f;

    private bool _lookAtIcebearg = false;
    private float _currentMove;
    private Vector3 _startPos;
    private Quaternion _startRot;

    private bool _isWaiting = false;
    private float _waitTimer = 0f;
    private bool _isReturning = false;
    private Vector3 _returnStartPos;
    private Quaternion _returnStartRot;


    void Start()
    {
        if (_camSpline == null) { _camSpline = GameObject.FindGameObjectWithTag("CameraPath").GetComponent<SplineContainer>(); }
        if (_target == null) { _target = GameObject.FindGameObjectWithTag("Player"); }
    }

    void LateUpdate()
    {
        if (_lookAtIcebearg)
        {
            LookUpdate();
        }
        else
        {
            FollowUpdate();
        }
    }

    private void FollowUpdate() {
        var spline = _camSpline.Spline;
        Vector3 targetLocalPos = _camSpline.transform.InverseTransformPoint(_target.transform.position);
        SplineUtility.GetNearestPoint(spline, targetLocalPos, out float3 nearestPointOnSpline, out float nearestT);
        _currentT = Mathf.Clamp01(nearestT + _followDistance / spline.GetLength());

        float3 localPoint = SplineUtility.EvaluatePosition(spline, _currentT);
        transform.position = _camSpline.transform.TransformPoint(localPoint);

        Vector3 direction = _camSpline.transform.TransformPoint(nearestPointOnSpline) - transform.position;
        direction.y = 0;
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Euler(
                transform.rotation.eulerAngles.x,
                targetRotation.eulerAngles.y,
                transform.rotation.eulerAngles.z
            );
        }
    }

    public void LookAtIcebearg() {
        _lookAtIcebearg = true;
        _target.GetComponent<FrogInputController>().canJump = false;
        _startPos = transform.position;
        _startRot = transform.rotation;
        _currentMove = 0f;
    }

    private void LookUpdate() {
        if (!_isWaiting && !_isReturning)
        {
            _currentMove += Time.deltaTime * _moveSpeed;
            _currentMove = Mathf.Clamp01(_currentMove);
            transform.position = Vector3.Lerp(_startPos, _icebeargRacursPos, _currentMove);
            transform.rotation = Quaternion.Slerp(_startRot, Quaternion.Euler(_icebeargRacursRot), _currentMove);
            if (_currentMove >= 1f)
            {
                transform.position = _icebeargRacursPos;
                transform.rotation = Quaternion.Euler(_icebeargRacursRot);
                _isWaiting = true;
                _waitTimer = 0f;
            }
        }
        else if (_isWaiting)
        {
            _waitTimer += Time.deltaTime;
            if (_waitTimer >= _lookDuration)
            {
                _isWaiting = false;
                _isReturning = true;
                _returnStartPos = transform.position;
                _returnStartRot = transform.rotation;
                _currentMove = 0f;
            }
        }

        else if (_isReturning)
        {
            _currentMove += Time.deltaTime * _moveSpeed;
            _currentMove = Mathf.Clamp01(_currentMove);

            transform.position = Vector3.Lerp(_returnStartPos, _startPos, _currentMove);
            transform.rotation = Quaternion.Slerp(_returnStartRot, _startRot, _currentMove);

            if (_currentMove >= 1f)
            {
                transform.position = _startPos;
                transform.rotation = _startRot;

                _lookAtIcebearg = false;
                _isReturning = false;
                _target.GetComponent<FrogInputController>().canJump = true;
            }
        }
    }
}
