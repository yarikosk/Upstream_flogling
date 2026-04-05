using System;
using UnityEngine;

public class FrogInputController : MonoBehaviour
{
    [SerializeField] private float _jumpRadius = 2f;
    [SerializeField] private Texture2D _pullCursor;

    private Vector3 _jumpVector;
    private bool _isPulling = false;

    public Action<Vector3> OnJumpInput;

    void Update()
    {
        if (_isPulling) {
            _jumpVector = GetJumpVector();
            ShowVectorJump(_jumpVector);
            Debug.Log(_jumpVector);
        
            if(Input.GetMouseButtonUp(0)) {
                _isPulling = false;
                OnJumpInput?.Invoke(_jumpVector);
                Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            }
        }
    }

    private void OnMouseDown()
    {
        _isPulling = true;
    }
    private void OnMouseEnter()
    {
        Cursor.SetCursor(_pullCursor, Vector2.zero, CursorMode.Auto);
    }
    private void OnMouseExit()
    {
        if (!_isPulling) {
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        }
    }

    private Vector3 GetJumpVector() {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, transform.position);
        if (groundPlane.Raycast(ray, out float enter)) {
            Vector3 jumpVector = (ray.GetPoint(enter) - transform.position);
            if (jumpVector.magnitude > _jumpRadius) { 
                jumpVector = jumpVector.normalized * _jumpRadius;
            }
            return jumpVector;
        }
        return Vector3.zero;
    }

    private void ShowVectorJump(Vector3 jumpVector) { 
    
    }
}
