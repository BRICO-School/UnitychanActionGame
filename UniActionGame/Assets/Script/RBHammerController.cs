using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RBHammerController : MonoBehaviour
{
    //ふりこに加える力の大きさ
    public float pendulumPower = 0;
    //ふりこに加える力の向き
    public string toward = "x";
    //ふりこに力を加える間隔（秒）
    public float forceIntervalSeconds = 0;
    float rotateTime = 0;
    Rigidbody rb;

    // Start is called before the first frame update
    void Start()
    {
        rb = this.transform.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        //前回力を加えた時間から設定した秒数経っている、または、最初期であれば
        if (rotateTime + forceIntervalSeconds < Time.time || rotateTime == 0)
        {
            //x軸回転するために、z方向に力を加える
            if (toward.Equals("x"))
            {
                if (this.transform.rotation.x >= 0)
                {
                    rb.AddForce(0, 0, pendulumPower);
                }
                rotateTime = Time.time;
                //z軸回転するために、x方向に力を加える
            }
            else if (toward.Equals("z"))
            {
                if (this.transform.rotation.z >= 0)
                {
                    rb.AddForce(pendulumPower, 0, 0);
                    rotateTime = Time.time;
                }
            }
        }
    }
}