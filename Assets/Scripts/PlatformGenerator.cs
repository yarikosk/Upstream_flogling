using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;
using static UnityEditor.Experimental.GraphView.GraphView;
using static UnityEngine.GraphicsBuffer;

public class PlatformGenerator : MonoBehaviour
{
    public GameObject[] splines;
    public GameObject[] prefabs;
    public GameObject platformPrefab;
    private SplineAnimate splineAnimate;

    private float timer;
    public float maxSpawnTime;
    public float minSpawnTime;
    private float spawnTime;

    public GameObject target;
    public float spawnRadius;
    public float removeRadius;
    public float distanceBetween;


    private List<GameObject> _platforms = new List<GameObject>();
    private GameObject _platf;
 

    void Start()
    {
        if (target == null) { target = GameObject.FindGameObjectWithTag("Player"); }
        spawnTime = UnityEngine.Random.Range(minSpawnTime, maxSpawnTime);
        splines = GameObject.FindGameObjectsWithTag("RiverPath");
    }

    void LateUpdate()
    {
        //Спавн

        if (_platf == null)
        {
            int prefChance = UnityEngine.Random.Range(0, 100);
            if (prefChance <= 20) { platformPrefab = prefabs[0]; }
            else if (prefChance > 20 && prefChance <= 60) { platformPrefab = prefabs[1]; }
            else if (prefChance > 60) { platformPrefab = prefabs[2]; }

            Vector3 offs = new Vector3(0f, -20f, 0f);
            _platf = Instantiate(platformPrefab, offs, Quaternion.identity);
            _platf.SetActive(false);

            splineAnimate = _platf.GetComponent<SplineAnimate>();
            int rand = UnityEngine.Random.Range(0, splines.Length);
            splineAnimate.Container = splines[rand].GetComponent<SplineContainer>();
            var spline = splines[rand].gameObject.GetComponent<SplineContainer>().Spline;

            Vector3 targetLocalPos = splines[rand].GetComponent<SplineContainer>().transform.InverseTransformPoint(target.transform.position);
            SplineUtility.GetNearestPoint(spline, targetLocalPos, out float3 nearestPointOnSpline, out float nearestT);
            float offsetT = spawnRadius / spline.GetLength();
            float spawnT = nearestT - offsetT;
            splineAnimate.StartOffset = spawnT;

            float3 pointOnSpline = SplineUtility.EvaluatePosition(spline, Mathf.Clamp01(spawnT));
            _platf.transform.position = splines[rand].GetComponent<SplineContainer>().transform.TransformPoint(pointOnSpline);
            _platf.transform.rotation = Quaternion.Euler(0, UnityEngine.Random.Range(0, 360), 0);
            splineAnimate.Pause();
        }
        if (_platf != null && CheckDistance(_platf.transform.position))
        {
            timer += Time.deltaTime;
            if (timer >= spawnTime)
            {
                _platforms.Add(_platf);
                _platf.SetActive(true);
                splineAnimate = _platf.GetComponent<SplineAnimate>();
                splineAnimate.Play();

                spawnTime = UnityEngine.Random.Range(minSpawnTime, maxSpawnTime);
                timer = 0;
                _platf = null;
            }
        }

        //Удаление

        for (int i = _platforms.Count - 1; i >= 0; i--)
        {
            if (_platforms[i] == null)
            {
                _platforms.RemoveAt(i);
                continue;
            }

            float distance = (_platforms[i].transform.position - target.transform.position).magnitude;
            float splineProgress = _platforms[i].GetComponent<SplineAnimate>().NormalizedTime +
                                  _platforms[i].GetComponent<SplineAnimate>().StartOffset;

            if (distance >= removeRadius || splineProgress >= 1)
            {
                Destroy(_platforms[i]);
                _platforms.RemoveAt(i);
            }
        }

    }

    private bool CheckDistance(Vector3 newPos) {
        foreach (var plat in _platforms) {
            if ((plat.transform.position - newPos).magnitude <= distanceBetween) {
                return false;
            }
        }
        return true;
    }
}

