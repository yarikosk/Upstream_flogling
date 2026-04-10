using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;

public class PlatformGenerator : MonoBehaviour
{
    public GameObject[] splines;
    public GameObject platform;
    private SplineAnimate splineAnimate;
    private float timer;
    public float maxSpawnTime;
    public float minSpawnTime;
    private float spawnTime;

    void Start()
    {
        spawnTime = Random.Range(minSpawnTime, maxSpawnTime);
        splines = GameObject.FindGameObjectsWithTag("RiverPath");
        splineAnimate = platform.GetComponent<SplineAnimate>();
        splineAnimate.MaxSpeed = 30;
    }
    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnTime)
        {
            int rand = Random.Range(0, splines.Length);
            
            spawnTime = Random.Range(minSpawnTime, maxSpawnTime);
            splineAnimate.Container = splines[rand].GetComponent<SplineContainer>();
            timer = 0;
            platform.gameObject.transform.rotation = Quaternion.Euler(0, Random.Range(0,360), 0);
            Instantiate(platform);
        }
        
        
    }
}
