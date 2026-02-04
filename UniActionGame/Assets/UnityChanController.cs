using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnityChanController : MonoBehaviour
{
    public Vector3 stageStartPos;
    public Quaternion stageStartQur;
    float speed = 1f;
    float jumpTime = 0;
    bool isJumpStart = false;

    Rigidbody rb;
    BoxCollider bc;
    GameController gc;
    Animator animator;

    bool isRunning = false;

    // Use this for initialization
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = this.transform.GetComponent<Rigidbody>();
        bc = this.transform.GetComponent<BoxCollider>();
        gc = GameObject.Find("Maze").GetComponent<GameController>();
        stageStartPos = this.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        // 前進・後退の入力（-1 ～ 1）
        float accel = Input.GetAxis("Vertical");
        // 左右回転の入力
        float toward = Input.GetAxis("Horizontal");

        // Speed をアニメーターへ反映
        animator.SetFloat("Speed", accel);

        // ---------------------------
        // ★ 走りトグル（Shift で切替）
        // ---------------------------
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            isRunning = !isRunning;
            // ※アニメにはまだ反映しない（足踏み防止）
        }

        // ---------------------------
        // ★ アニメの走り状態は
        //    「トグルON ＋ accel > 0」の時だけ true
        // ---------------------------
        bool runAnim = isRunning && accel > 0.1f;
        animator.SetBool("isRun", runAnim);

        // スピード値（実際の移動速度）も切り替え
        speed = isRunning ? 2f : 1f;


        // ---------------------------
        // ★ 移動
        // ---------------------------
        Vector3 unityChanVec = Vector3.forward * Time.deltaTime * accel * speed;

        transform.Translate(unityChanVec);
        transform.Rotate(0, toward * 2, 0);


        // ---------------------------
        // ★ ジャンプ（元のまま）
        // ---------------------------
        if (Input.GetKeyDown(KeyCode.Space))
        {
            animator.SetBool("isJump", true);
            jumpTime = Time.time;
            isJumpStart = true;
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {
            animator.SetBool("isJump", false);
        }


        if (isJumpStart)
        {
            if (Time.time - jumpTime >= 0.2f)
            {
                // 何も無効化しないようにコメントアウト済み
            }

            if (Time.time - jumpTime >= 1.2f)
            {
                isJumpStart = false;
            }
        }


        // ---------------------------
        // リセット
        // ---------------------------
        if (this.transform.position.y <= -10 || Input.GetKey(KeyCode.R))
        {
            this.transform.position = stageStartPos;
            this.transform.rotation = stageStartQur;
            rb.velocity = Vector3.zero;
        }
    }

    public void OnCollisionEnter(Collision colInfo)
    {
        Debug.Log("Hit: " + colInfo.gameObject.name);

        if (colInfo.gameObject.name.Equals("Chest"))
        {
            gc.GameClear();
        }
    }
}
