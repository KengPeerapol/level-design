using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ClearSky
{
    public class DemoCollegeStudentController : MonoBehaviour
    {
        public float movePower = 10f;

        private Rigidbody2D rb;
        private Animator anim;

        // --- กำหนด Input Action สำหรับเดินเท่านั้น ---
        private InputAction moveAction;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            anim = GetComponent<Animator>();

            // ตั้งค่าการเดิน (ซ้าย-ขวา) ผูกกับปุ่ม A/D หรือ ลูกศรซ้าย/ขวา
            moveAction = new InputAction("Move");
            moveAction.AddCompositeBinding("1DAxis")
                .With("Negative", "<Keyboard>/a")
                .With("Positive", "<Keyboard>/d")
                .With("Negative", "<Keyboard>/leftArrow")
                .With("Positive", "<Keyboard>/rightArrow");
        }

        void OnEnable()
        {
            moveAction.Enable();
        }

        void OnDisable()
        {
            moveAction.Disable();
        }

        private void Update()
        {
            // เรียกใช้ฟังก์ชันเดินตลอดเวลา
            Run();
        }

        void Run()
        {
            float moveInput = moveAction.ReadValue<float>();

            Vector3 currentScale = transform.localScale;
            float scaleX = Mathf.Abs(currentScale.x);

            Vector3 moveVelocity = Vector3.zero;
            anim.SetBool("isRun", false);

            if (moveInput < 0)
            {
                // หันซ้าย (เอา direction ออกแล้ว)
                moveVelocity = Vector3.left;
                transform.localScale = new Vector3(-scaleX, currentScale.y, currentScale.z);
                anim.SetBool("isRun", true);
            }
            else if (moveInput > 0)
            {
                // หันขวา (เอา direction ออกแล้ว)
                moveVelocity = Vector3.right;
                transform.localScale = new Vector3(scaleX, currentScale.y, currentScale.z);
                anim.SetBool("isRun", true);
            }

            transform.position += moveVelocity * movePower * Time.deltaTime;
        }
    }
}