using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;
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
    

    private List<GameObject> _platforms = new List<GameObject>();

    void Start()
    {
        if (target == null) { target = GameObject.FindGameObjectWithTag("Player"); }
        spawnTime = UnityEngine.Random.Range(minSpawnTime, maxSpawnTime);
        splines = GameObject.FindGameObjectsWithTag("RiverPath");
    }
    
    void Update()
    {
        //Спавн
        if (_platforms.Count == 0 || (_platforms[_platforms.Count-1].transform.position - target.transform.position).magnitude <= spawnRadius)
        {
            timer += Time.deltaTime;
            if (timer >= spawnTime)
            {
                int prefChance = UnityEngine.Random.Range(0, 100);
                if (prefChance <= 20) { platformPrefab = prefabs[0]; }
                else if ( prefChance > 20 && prefChance <= 60 ) { platformPrefab = prefabs[1]; }
                else if (prefChance > 60) { platformPrefab = prefabs[2]; }

                Vector3 offs = new Vector3(0f, -20f, 0f);
                GameObject platf = Instantiate(platformPrefab, offs, Quaternion.identity);

                splineAnimate = platf.GetComponent<SplineAnimate>();
                int rand = UnityEngine.Random.Range(0, splines.Length);
                splineAnimate.Container = splines[rand].GetComponent<SplineContainer>();
                var spline = splines[rand].gameObject.GetComponent<SplineContainer>().Spline;

                Vector3 targetLocalPos = splines[rand].GetComponent<SplineContainer>().transform.InverseTransformPoint(target.transform.position);
                SplineUtility.GetNearestPoint(spline, targetLocalPos, out float3 nearestPointOnSpline, out float nearestT);
                float offsetT = spawnRadius / spline.GetLength();
                splineAnimate.StartOffset = nearestT - offsetT;
                platf.gameObject.transform.rotation = Quaternion.Euler(0, UnityEngine.Random.Range(0, 360), 0);
                splineAnimate.Play();

                spawnTime = UnityEngine.Random.Range(minSpawnTime, maxSpawnTime);
                timer = 0;
                _platforms.Add(platf);
            }
        }

        //Удаление
        /*
        int maxCheckCount = 5;
        int checkedCount = 0;

        for (int i = 0; i < _platforms.Count && checkedCount < maxCheckCount;)
        {
            GameObject platform = _platforms[i];

            if (platform == null)
            {
                _platforms.RemoveAt(i);
                continue;
            }

            float distance = Vector3.Distance(platform.transform.position, target.transform.position);
            float splineProgress = platform.GetComponent<SplineAnimate>().NormalizedTime +
                                  platform.GetComponent<SplineAnimate>().StartOffset;

            if (distance >= removeRadius || splineProgress >= 1f)
            {
                Destroy(platform);
                _platforms.RemoveAt(i);
                checkedCount = 0;
            }
            else
            {
                i++;
                checkedCount++;
            }
        }*/

        /*int checkCount = 5;
        while (_platforms.Count>0 && ((_platforms[0].transform.position - target.transform.position).magnitude >= removeRadius
            || (_platforms[0].GetComponent<SplineAnimate>().NormalizedTime + _platforms[0].GetComponent<SplineAnimate>().StartOffset >= 1))) {
            Destroy(_platforms[0]);
            _platforms.RemoveAt(0);
        }*/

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

        //Debug.Log(_platforms.Count);

    }
}
