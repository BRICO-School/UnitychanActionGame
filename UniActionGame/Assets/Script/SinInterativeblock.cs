using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SinInterativeblock : MonoBehaviour
{
    public float speed = 0;
    public float distance = 0;
    public string moveToward = "x";
    Vector3 startPos;
    Vector3 unitychanMoveVec;
    Vector3 blockMoveVec;
    Rigidbody blockRB;
    Rigidbody unitychanRB;
    float deltaX = 0;
    float prevX = 0;
    float deltaZ = 0;
    float prevZ = 0;
    // Start is called before the first frame update
    void Start()
    {
        startPos = this.transform.position;
        blockRB = this.transform.GetComponent<Rigidbody>();
        prevZ = this.transform.position.z;
    }

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate()
    {
        if (moveToward.Equals("x"))
        {
            //Sin波に沿ってブロックを移動させる（反復運動）
            blockMoveVec = new Vector3(
                startPos.x, startPos.y, Mathf.Sin((Time.time) * speed) * distance + startPos.z);
            blockRB.MovePosition(blockMoveVec);
            //1フレームに移動した距離を計算
            deltaX = this.transform.position.x - prevX;
            //前フレームの位置を記録する
            prevX = this.transform.position.x;
        }
        else if (moveToward.Equals("z"))
        {
            //Sin波に沿ってブロックを移動させる（反復運動）
            blockMoveVec = new Vector3(
                startPos.x, startPos.y, Mathf.Sin((Time.time) * speed) * distance + startPos.z);
            blockRB.MovePosition(blockMoveVec);
            //1フレームに移動した距離を計算
            deltaZ = this.transform.position.z - prevZ;
            //前フレームの位置を記録する
            prevZ = this.transform.position.z;
        }
    }

    void OnCollisionStay(Collision collisionInfo)
    {
        if (collisionInfo.transform.name.Equals("unitychan"))
        {
            //転倒しないように乗っている間は、ユニティちゃんの回転を制限する
            unitychanRB = collisionInfo.transform.GetComponent<Rigidbody>();
            unitychanRB.constraints =
                RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

            //ユニティちゃんを台の移動分だけワールド座標に沿って移動させる
            unitychanMoveVec = collisionInfo.transform.position;
            if (moveToward.Equals("x"))
            {
                unitychanMoveVec.x += deltaX;
                collisionInfo.transform.position = unitychanMoveVec;
            }
            else if (moveToward.Equals("z"))
            {
                unitychanMoveVec.z += deltaZ;
                collisionInfo.transform.position = unitychanMoveVec;
            }

        }
    }
    //ユニティちゃんが外れたら、回転の制限を無くす
    void OnCollisionExit(Collision collisionInfo)
    {
        if (collisionInfo.transform.name.Equals("unitychan"))
        {
            collisionInfo.transform.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.None;
        }
    }
}
