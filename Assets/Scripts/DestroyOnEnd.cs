using UnityEngine;
using UnityEngine.Splines;

public class DestroyOnEnd : MonoBehaviour
{
    void Update()
    {
        if (this.GetComponent<SplineAnimate>().NormalizedTime + this.GetComponent<SplineAnimate>().StartOffset >= 1) 
        { 
            Destroy(this.gameObject);
            //Debug.Log("Destroyed");
        }
    }
}
