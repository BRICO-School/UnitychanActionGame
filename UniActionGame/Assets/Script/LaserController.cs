using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserController : MonoBehaviour
{
    public float speed = 0;
    public float distance = 0;
    float nextY = 0;
    int toward = 1;
    float startY = 0;
    GameController gc;

    // Start is called before the first frame update
    void Start()
    {
        startY = this.transform.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        //往復運動させる
        this.transform.Translate(0, speed * 0.01f * toward, 0);
        if (startY + distance < this.transform.position.y || startY > this.transform.position.y)
        {
            toward *= -1;
        }
    }
    //レーザー部分に衝突した場合は、ユニティちゃんをリスタート時に戻す
    void OnTriggerEnter(Collider colliderInfo)
    {
        if (colliderInfo.gameObject.name.Equals("unitychan"))
        {
            gc = GameObject.Find("Cource").transform.GetComponent<GameController>();
            gc.UnityChanRestart();
        }
    }
}
