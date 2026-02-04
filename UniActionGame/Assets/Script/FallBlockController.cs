using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallBlockController : MonoBehaviour
{
    //ユニティちゃんが乗ってから落ち始めるまでの時間
    public float fallStartTime = 0;
    float collisionTime = -1;
    Vector3 startPos;
    Quaternion startRotate;
    Rigidbody rb;
    // Start is called before the first frame update
    void Start()
    {
        rb = this.transform.GetComponent<Rigidbody>();
        //物理演算を無効化する
        rb.isKinematic = true;
        startPos = this.transform.position;
        startRotate = this.transform.rotation;
    }

    // Update is called once per frame
    void Update()
    {
        //ユニティちゃんが乗ってから落ち始めるまでの時間が経過した、かつ、変数が初期値ではない場合
        if (collisionTime + fallStartTime < Time.time && collisionTime != -1)
        {
            //物理演算を有効化する
            rb.isKinematic = false;
        }
        //落ちてから3秒経っている、かつ、変数が初期値ではない場合
        if (collisionTime + fallStartTime + 3 < Time.time && collisionTime != -1)
        {
            //物理演算を無効化する
            rb.isKinematic = true;
            //向きをスタート時の向きに合わせる
            this.transform.rotation = startRotate;
            //位置をスタート時の位置に10×delta Time分移動させる
            this.transform.position =
                Vector3.MoveTowards(transform.position, startPos, 50 * Time.deltaTime);
            //オブジェクトがスタート位置に戻った
            if (this.transform.position == startPos)
            {
                //変数を初期値にセットする
                collisionTime = -1;
            }
        }
    }
    //ユニティちゃんが衝突した時間を変数にセットする
    void OnCollisionEnter(Collision collisionInfo)
    {
        if (collisionInfo.transform.name.Equals("unitychan"))
        {
            collisionTime = Time.time;
        }
    }
}