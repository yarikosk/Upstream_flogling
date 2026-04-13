using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class FrogInputController : MonoBehaviour
{
    [SerializeField] private Texture2D _pullCursor;
    [SerializeField] private LineRenderer _jumpArrow;
    [SerializeField] private float _jumpArrowHeight;
    [SerializeField] private int _positionsCount = 10;

    [SerializeField] private float _jumpMaxRadius = 10f;
    [SerializeField] private float _jumpMinRadius = 1f;

    private Vector3 _jumpVector;
    private bool _isPulling = false;
    public bool canJump = true;

    public Action<Vector3> OnJumpInput;

    private void Start()
    {
        _jumpArrow.enabled = false;
    }
    void Update()
    {
        if (_isPulling) {
            _jumpVector = GetJumpVector();
            ShowVectorJump(_jumpVector);
        
            if(Input.GetMouseButtonUp(0)) {
                _isPulling = false;
                canJump = false;
                _jumpArrow.enabled = false;
                OnJumpInput?.Invoke(-1*_jumpVector);
                UnityEngine.Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            }
        }
    }

    private void OnMouseDown()
    {
        if (canJump)
        {
            _isPulling = true;
            _jumpArrow.enabled = true;
        }
    }
    private void OnMouseEnter()
    {
        if (canJump) {
            UnityEngine.Cursor.SetCursor(_pullCursor, Vector2.zero, CursorMode.Auto);
        }
    }
    private void OnMouseExit()
    {
        if (!_isPulling) {
            UnityEngine.Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        }
    }

    private Vector3 GetJumpVector() {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, transform.position);
        if (groundPlane.Raycast(ray, out float enter)) {
            Vector3 jumpVector = (ray.GetPoint(enter) - transform.position);
            jumpVector += (jumpVector.normalized * _jumpMinRadius);
            if (jumpVector.magnitude > _jumpMaxRadius)
            {
                jumpVector = jumpVector.normalized * _jumpMaxRadius;
            }
            return jumpVector;
        }
        return Vector3.zero;
    }

    private void ShowVectorJump(Vector3 jumpVector) {
        _jumpArrow.positionCount = _positionsCount;
        for (int i=0; i<_positionsCount; i++)
        {
            Vector3 point = CalculateParabolicPoint(transform.position, transform.position-jumpVector, _jumpArrowHeight, i / (float)_positionsCount);
            _jumpArrow.SetPosition(i, point);
        }
    }

    Vector3 CalculateParabolicPoint(Vector3 start, Vector3 end, float height, float t)
    {
        Vector3 linearPoint = Vector3.Lerp(start, end, t);
        linearPoint.y += height * 4 * t * (1 - t);
        return linearPoint;
    }

    public void JumpToPoint(Vector3 point) {
        OnJumpInput?.Invoke(point - transform.position);
    }
}
