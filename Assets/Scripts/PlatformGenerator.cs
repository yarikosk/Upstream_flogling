using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;
using static UnityEngine.GraphicsBuffer;

public class PlatformGenerator : MonoBehaviour
{
    public GameObject[] splines;
    public GameObject platform;
    private SplineAnimate splineAnimate;
    private float timer;
    public float maxSpawnTime;
    public float minSpawnTime;
    private float spawnTime;
    public GameObject target;
    public float spawnRadius;

    void Start()
    {
        if (target == null) { target = GameObject.FindGameObjectWithTag("Player"); }
        spawnTime = UnityEngine.Random.Range(minSpawnTime, maxSpawnTime);
        splines = GameObject.FindGameObjectsWithTag("RiverPath");
    }
    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnTime)
        {
            Vector3 offs = new Vector3(0f, -20f, 0f);
            GameObject platf = Instantiate(platform, offs, Quaternion.identity);
            splineAnimate = platf.GetComponent<SplineAnimate>();
            int rand = UnityEngine.Random.Range(0, splines.Length);
            spawnTime = UnityEngine.Random.Range(minSpawnTime, maxSpawnTime);
            splineAnimate.Container = splines[rand].GetComponent<SplineContainer>();
            var spline = splines[rand].gameObject.GetComponent<SplineContainer>().Spline;
            timer = 0;
            Vector3 targetLocalPos = splines[rand].GetComponent<SplineContainer>().transform.InverseTransformPoint(target.transform.position);
            SplineUtility.GetNearestPoint(spline, targetLocalPos, out float3 nearestPointOnSpline, out float nearestT);
            float offsetT = spawnRadius / spline.GetLength();
            splineAnimate.StartOffset = nearestT - offsetT;
            platf.gameObject.transform.rotation = Quaternion.Euler(0, UnityEngine.Random.Range(0, 360), 0);
            splineAnimate.Play();
        }
        
        
    }
}
