using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

public class CameraMovement : MonoBehaviour
{
    public SplineContainer camSpline;
    public GameObject target;
    public Camera mainCamera;
    
    void Start()
    {
        if (camSpline == null) { camSpline = GameObject.FindGameObjectWithTag("CameraPath").GetComponent<SplineContainer>(); }
        if (target == null) { target = GameObject.FindGameObjectWithTag("Player"); }
        if (mainCamera == null) { mainCamera = FindFirstObjectByType<Camera>(); }
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        var spline = camSpline.Spline;
        SplineUtility.GetNearestPoint(spline, target.transform.position,out float3 nearest,out float nearestT);
        nearest = (Vector3)nearest;
        float offset = Vector3.Distance(target.transform.position, mainCamera.transform.position);

        //Vector3 cameraPosition = GetPointAtDistanceFromT(spline,nearestT,-_targetDistance);
    }
}
