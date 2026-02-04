using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public bool isPlay = true;
    public bool isGoalCollision = false;
    public float winCollisionTime = 0;
    UnityChanController uc;
    int restartNum = 0;
    readonly int LOSE_RESTART_NUM = 3;

    // Start is called before the first frame update
    void Start()
    {
        uc = GameObject.Find("unitychan").transform.GetComponent<UnityChanController>();
    }

    // Update is called once per frame
    void Update()
    {
        //ゴールオブジェクトに触れた時点から2秒間、勝利判定が有効だった場合、勝利アニメーションをする
        if (isGoalCollision && winCollisionTime + 2 < Time.time)
        {
            uc.WinAnimation();
            isPlay = false;
        }
    }

    public void UnityChanRestart()
    {
        restartNum++;
        //一定回数リスタートした時、敗北アニメーションをする
        if (restartNum >= LOSE_RESTART_NUM)
        {
            uc.LoseAnimation();
            isPlay = false;
        }
        else
        {
            uc.RestartAnimation();
        }
    }
}
