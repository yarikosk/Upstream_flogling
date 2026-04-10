using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;

public class PlatformGenerator : MonoBehaviour
{
    public GameObject[] splines;
    public GameObject platform;
    private SplineAnimate splineAnimate;

    void Start()
    {
        splines = GameObject.FindGameObjectsWithTag("RiverPath");
        Instantiate(platform);
        splineAnimate = platform.GetComponent<SplineAnimate>();
        int rand = Random.Range(0, splines.Length);
        splineAnimate.Container = splines[rand].GetComponent<SplineContainer>();
        splineAnimate.AnimationMethod = SplineAnimate.Method.Speed;
        splineAnimate.MaxSpeed = 30;
        //Debug.Log(rand);
        Debug.Log(splineAnimate.Container);
        splineAnimate.Play();
    }
    // Update is called once per frame
    void Update()
    {
        /*
        int rand = Random.Range(0, splines.Length);
        splineAnimate.Container = splines[rand].GetComponent<SplineContainer>();
        splineAnimate.Duration = 10f;
        */
    }
}
