using UnityEngine;
using UnityEngine.Splines;

public class DestroyOnEnd : MonoBehaviour
{
    void Update()
    {
        if (this.GetComponent<SplineAnimate>().NormalizedTime == 1) { Destroy(this.gameObject); Debug.Log("Destroyed"); }
    }
}
