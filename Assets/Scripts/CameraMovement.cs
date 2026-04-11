using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.UIElements;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private SplineContainer _camSpline;
    [SerializeField] private GameObject _target;
    [SerializeField] private float _followDistance = 3f;

    private float _currentT;

    
    void Start()
    {
        if (_camSpline == null) { _camSpline = GameObject.FindGameObjectWithTag("CameraPath").GetComponent<SplineContainer>(); }
        if (_target == null) { _target = GameObject.FindGameObjectWithTag("Player"); }
    }

    void LateUpdate()
    {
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
}
