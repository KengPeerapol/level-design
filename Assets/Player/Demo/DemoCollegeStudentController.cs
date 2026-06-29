using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; // สำคัญมาก: เรียกใช้งาน New Input System

namespace ClearSky
{
    public class DemoCollegeStudentController : MonoBehaviour
    {
        public float movePower = 10f;
        public float KickBoardMovePower = 15f;
        public float jumpPower = 20f; //Set Gravity Scale in Rigidbody2D Component to 5

        private Rigidbody2D rb;
        private Animator anim;
        private int direction = 1;
        bool isJumping = false;
        private bool alive = true;
        private bool isKickboard = false;

        // --- กำหนด Input Actions ---
        private InputAction moveAction;
        private InputAction jumpAction;
        private InputAction attackAction;
        private InputAction hurtAction;
        private InputAction dieAction;
        private InputAction kickboardAction;
        private InputAction restartAction;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            anim = GetComponent<Animator>();

            // 1. ตั้งค่าการเดิน (ซ้าย-ขวา) ผูกกับปุ่ม A/D หรือ ลูกศรซ้าย/ขวา
            moveAction = new InputAction("Move");
            moveAction.AddCompositeBinding("1DAxis")
                .With("Negative", "<Keyboard>/a")
                .With("Positive", "<Keyboard>/d")
                .With("Negative", "<Keyboard>/leftArrow")
                .With("Positive", "<Keyboard>/rightArrow");

            // 2. ตั้งค่าการกระโดด (Spacebar, W หรือ ลูกศรขึ้น)
            jumpAction = new InputAction("Jump", binding: "<Keyboard>/space");
            jumpAction.AddBinding("<Keyboard>/w");
            jumpAction.AddBinding("<Keyboard>/upArrow");

            // 3. ตั้งค่าปุ่มตัวเลขต่างๆ (1, 2, 3, 4, 0)
            attackAction = new InputAction("Attack", binding: "<Keyboard>/1");
            hurtAction = new InputAction("Hurt", binding: "<Keyboard>/2");
            dieAction = new InputAction("Die", binding: "<Keyboard>/3");
            kickboardAction = new InputAction("Kickboard", binding: "<Keyboard>/4");
            restartAction = new InputAction("Restart", binding: "<Keyboard>/0");
        }

        // ต้องเปิดใช้งาน Action เมื่อสคริปต์ถูกเปิด
        void OnEnable()
        {
            moveAction.Enable();
            jumpAction.Enable();
            attackAction.Enable();
            hurtAction.Enable();
            dieAction.Enable();
            kickboardAction.Enable();
            restartAction.Enable();
        }

        // ต้องปิดใช้งาน Action เมื่อสคริปต์ถูกปิด เพื่อป้องกัน Error
        void OnDisable()
        {
            moveAction.Disable();
            jumpAction.Disable();
            attackAction.Disable();
            hurtAction.Disable();
            dieAction.Disable();
            kickboardAction.Disable();
            restartAction.Disable();
        }

        private void Update()
        {
            Restart();
            if (alive)
            {
                Hurt();
                Die();
                Attack();
                Jump();
                KickBoard();
                Run();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            anim.SetBool("isJump", false);
        }

        void KickBoard()
        {
            // เปลี่ยนจาก Input.GetKeyDown มาใช้ WasPressedThisFrame()
            if (kickboardAction.WasPressedThisFrame())
            {
                // สลับค่า true/false ไปมาได้เลย โค้ดจะสั้นลง
                isKickboard = !isKickboard;
                anim.SetBool("isKickBoard", isKickboard);
            }
        }

        void Run()
        {
            // อ่านค่าแกน X จะได้ -1 (ซ้าย), 0 (ไม่กด), หรือ 1 (ขวา)
            float moveInput = moveAction.ReadValue<float>();

            Vector3 currentScale = transform.localScale;
            float scaleX = Mathf.Abs(currentScale.x); // ป้องกันบัคตัวละครใหญ่ขึ้น

            if (!isKickboard)
            {
                Vector3 moveVelocity = Vector3.zero;
                anim.SetBool("isRun", false);

                if (moveInput < 0)
                {
                    direction = -1;
                    moveVelocity = Vector3.left;
                    transform.localScale = new Vector3(-scaleX, currentScale.y, currentScale.z);

                    if (!anim.GetBool("isJump")) anim.SetBool("isRun", true);
                }
                else if (moveInput > 0)
                {
                    direction = 1;
                    moveVelocity = Vector3.right;
                    transform.localScale = new Vector3(scaleX, currentScale.y, currentScale.z);

                    if (!anim.GetBool("isJump")) anim.SetBool("isRun", true);
                }
                transform.position += moveVelocity * movePower * Time.deltaTime;
            }
            else // isKickboard == true
            {
                Vector3 moveVelocity = Vector3.zero;
                if (moveInput < 0)
                {
                    direction = -1;
                    moveVelocity = Vector3.left;
                    transform.localScale = new Vector3(-scaleX, currentScale.y, currentScale.z);
                }
                else if (moveInput > 0)
                {
                    direction = 1;
                    moveVelocity = Vector3.right;
                    transform.localScale = new Vector3(scaleX, currentScale.y, currentScale.z);
                }
                transform.position += moveVelocity * KickBoardMovePower * Time.deltaTime;
            }
        }

        void Jump()
        {
            if (jumpAction.WasPressedThisFrame() && !anim.GetBool("isJump"))
            {
                isJumping = true;
                anim.SetBool("isJump", true);
            }
            if (!isJumping) return;

            // เนื่องจากคุณใช้ Unity 6 การใช้ linearVelocity ถูกต้องแล้วครับ
            rb.linearVelocity = Vector2.zero;
            Vector2 jumpVelocity = new Vector2(0, jumpPower);
            rb.AddForce(jumpVelocity, ForceMode2D.Impulse);

            isJumping = false;
        }

        void Attack()
        {
            if (attackAction.WasPressedThisFrame())
            {
                anim.SetTrigger("attack");
            }
        }

        void Hurt()
        {
            if (hurtAction.WasPressedThisFrame())
            {
                anim.SetTrigger("hurt");
                if (direction == 1)
                    rb.AddForce(new Vector2(-5f, 1f), ForceMode2D.Impulse);
                else
                    rb.AddForce(new Vector2(5f, 1f), ForceMode2D.Impulse);
            }
        }

        void Die()
        {
            if (dieAction.WasPressedThisFrame())
            {
                isKickboard = false;
                anim.SetBool("isKickBoard", false);
                anim.SetTrigger("die");
                alive = false;
            }
        }

        void Restart()
        {
            if (restartAction.WasPressedThisFrame())
            {
                isKickboard = false;
                anim.SetBool("isKickBoard", false);
                anim.SetTrigger("idle");
                alive = true;
            }
        }
    }
}