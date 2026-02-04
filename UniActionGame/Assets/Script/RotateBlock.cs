using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateBlock : MonoBehaviour
{
    public string modeStr = "constant";
    public float speed = 0;
    Rigidbody rb;
    // Start is called before the first frame update
    void Start()
    {
        rb = this.transform.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        //等速で回転させる
        if (modeStr.Equals("constant"))
        {
            rb.angularVelocity = Vector3.up * Mathf.PI * speed;
            //変則的に回転させる
        }
        else if (modeStr.Equals("sin"))
        {
            rb.angularVelocity = Vector3.up * Mathf.Abs(Mathf.Sin(speed * Time.time));
        }
    }
    //ユニティちゃんが転倒しないように、乗っている間はRigidbodyの回転を制限する
    void OnCollisionEnter(Collision collisionInfo)
    {
        Rigidbody unitychanRB = collisionInfo.transform.GetComponent<Rigidbody>();
        unitychanRB.constraints
            = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }
    //ユニティちゃんが外れたら、制限を解除する
    void OnCollisionExit(Collision collisionInfo)
    {
        Rigidbody unitychanRB = collisionInfo.transform.GetComponent<Rigidbody>();
        unitychanRB.constraints = RigidbodyConstraints.None;
    }
}
