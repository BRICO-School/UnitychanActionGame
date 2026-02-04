using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UniConOiteoku : MonoBehaviour
{
    public Vector3 stageStartPos;
    public Quaternion stageStartQur;

    float speed = 1f;
    float restartTime = 0;

    Rigidbody rb;
    Animator animator;
    GameController gc;

    // �ڒn����
    bool isGrounded = true;

    // �� �W�����v���̓N�[���^�C��
    float jumpLockTime = 0f;
    public float jumpCooldown = 0.2f;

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

            // �O�i
            Vector3 unityChanVec = Vector3.forward * Time.deltaTime * accel * speed;

            // ����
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

            // �� �W�����v�i�ڒn�{�N�[���^�C���j
            if (Input.GetKeyDown(KeyCode.Space)
               && isGrounded
               && Time.time > jumpLockTime)
            {
                animator.SetBool("isJump", true);
                isGrounded = false;

                // �W�����v���̓��b�N
                jumpLockTime = Time.time + jumpCooldown;

                rb.AddForce(Vector3.up * 5f, ForceMode.Impulse);
            }

            if (Input.GetKeyUp(KeyCode.Space))
            {
                animator.SetBool("isJump", false);
            }

            // �ړ��Ɖ�]
            transform.Translate(unityChanVec);
            transform.Rotate(0, toward * 2, 0);
        }


        // ���X�^�[�g�A�j���[�V�������� (This block is removed as isRestart boolean is no longer used for animation control)
        // if (animator.GetBool("isRestart"))
        // {
        //     if (restartTime + 1 < Time.time)
        //     {
        //         animator.SetBool("isRestart", false);
        //     }
        // }

        // ���� or R�L�[�Ń��X�^�[�g
        if (transform.position.y <= -10 || Input.GetKeyUp(KeyCode.R))
        {
            gc.UnityChanRestart();
        }
    }

    // �����ʒu�ɖ߂�
    void RestartPositionMove()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = stageStartPos;
        transform.rotation = stageStartQur;

        isGrounded = true;
        jumpLockTime = 0f;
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
        Debug.Log("Collided with: " + collisionInfo.gameObject.name + " Tag: " + collisionInfo.gameObject.tag);

        // �� Ground �ɐG�ꂽ��ڒn
        if (collisionInfo.gameObject.CompareTag("Ground"))
        {
            Debug.Log("Ground detected! Resetting Jump.");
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
