using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TFHammerController : MonoBehaviour
{
    public float speed = 0;
    float nowRotationX = 0;
    float nowRotationY = 0;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float nowRotationX = this.transform.rotation.eulerAngles.x;
        float nowRotationY = this.transform.rotation.eulerAngles.y;
        this.transform.eulerAngles =
            new Vector3(nowRotationX, nowRotationY, 90 * Mathf.Sin(Time.time * speed));
    }
}
