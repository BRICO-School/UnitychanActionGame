using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnityChanController : MonoBehaviour
{
    public Vector3 stageStartPos;
    public Quaternion stageStartQur;

    float speed = 1f;
    float restartTime = 0;

    Rigidbody rb;
    Animator animator;
    GameController gc;

    // 接地判定
    bool isGrounded = true;

    // ジャンプ入力クールタイム
    float jumpLockTime = 0f;
    public float jumpCooldown = 0.2f;

    // ★ Mキー：高さ固定用
    bool isHeightFixed = false;
    float fixedHeightY;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        stageStartPos = transform.position;
        stageStartQur = transform.rotation;
        gc = GameObject.Find("Cource").transform.GetComponent<GameController>();
    }

    void Update()
    {
        float accel = Input.GetAxis("Vertical");
        float toward = Input.GetAxis("Horizontal");

        if (gc.isPlay)
        {
            animator.SetFloat("Speed", accel);

            // 前進
            Vector3 unityChanVec = Vector3.forward * Time.deltaTime * accel * speed;

            // 走る
            if (Input.GetKeyDown(KeyCode.LeftShift))
            {
                animator.SetBool("isRun", true);
                speed = 2f;
            }
            if (Input.GetKeyUp(KeyCode.LeftShift))
            {
                animator.SetBool("isRun", false);
                speed = 1f;
            }

            // ジャンプ（接地＋クールタイム）
            if (Input.GetKeyDown(KeyCode.Space)
                && isGrounded
                && Time.time > jumpLockTime
                && !isHeightFixed)   // ★ 高さ固定中はジャンプ不可
            {
                animator.SetBool("isJump", true);
                isGrounded = false;

                jumpLockTime = Time.time + jumpCooldown;
                rb.AddForce(Vector3.up * 5f, ForceMode.Impulse);
            }

            if (Input.GetKeyUp(KeyCode.Space))
            {
                animator.SetBool("isJump", false);
            }

            // 移動と回転
            transform.Translate(unityChanVec);
            transform.Rotate(0, toward * 2, 0);
        }

        // ★ Mキー：高さ固定 ON / OFF
        if (Input.GetKeyDown(KeyCode.M))
        {
            isHeightFixed = !isHeightFixed;

            if (isHeightFixed)
            {
                // 現在位置 + 3 の高さで固定
                fixedHeightY = transform.position.y + 3f;

                rb.linearVelocity = Vector3.zero;
                rb.useGravity = false;
                isGrounded = false;
            }
            else
            {
                // 固定解除
                rb.useGravity = true;
            }
        }

        // 落下 or Rキーでリスタート
        if (transform.position.y <= -10 || Input.GetKeyUp(KeyCode.R))
        {
            gc.UnityChanRestart();
        }
    }

    // ★ 高さ固定中は毎フレーム Y 座標を補正
    void LateUpdate()
    {
        if (isHeightFixed)
        {
            Vector3 pos = transform.position;
            pos.y = fixedHeightY;
            transform.position = pos;
        }
    }

    // 初期位置に戻す
    void RestartPositionMove()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = stageStartPos;
        transform.rotation = stageStartQur;

        isGrounded = true;
        jumpLockTime = 0f;
        isHeightFixed = false;
        rb.useGravity = true;
    }

    public void RestartAnimation()
    {
        RestartPositionMove();
        animator.SetTrigger("RestartTrigger");
    }

    public void LoseAnimation()
    {
        RestartPositionMove();
        animator.SetBool("isLose", true);
    }

    public void WinAnimation()
    {
        animator.SetBool("isWin", true);
    }

    void OnCollisionEnter(Collision collisionInfo)
    {
        // Ground に触れたら接地
        if (collisionInfo.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            animator.SetBool("isJump", false);
        }

        if (collisionInfo.transform.name.Equals("Goal"))
        {
            gc.isGoalCollision = true;
            gc.winCollisionTime = Time.time;
        }
    }

    void OnCollisionExit(Collision collisionInfo)
    {
        if (collisionInfo.transform.name.Equals("Goal"))
        {
            gc.isGoalCollision = false;
        }
    }
}
