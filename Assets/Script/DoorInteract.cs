using UnityEngine;
using UnityEngine.SceneManagement; // สำหรับจัดการ Scene
using UnityEngine.InputSystem;   // สำหรับ New Input System

public class DoorInteract : MonoBehaviour
{
    private bool isPlayerNear = false;
    private InputAction interactAction;

    void Awake()
    {
        // สร้าง Input Action สำหรับปุ่ม E บนคีย์บอร์ด
        interactAction = new InputAction("Interact", binding: "<Keyboard>/e");
    }

    void OnEnable()
    {
        interactAction.Enable();
    }

    void OnDisable()
    {
        interactAction.Disable();
    }

    void Update()
    {
        // ถ้าผู้เล่นอยู่ใกล้ประตู และ กดปุ่ม E
        if (isPlayerNear && interactAction.WasPressedThisFrame())
        {
            // ดึงข้อมูลฉากปัจจุบันที่กำลังเล่นอยู่
            Scene currentScene = SceneManager.GetActiveScene();

            // หาเลขลำดับ (Index) ของฉากถัดไป
            int nextSceneIndex = currentScene.buildIndex + 1;

            // เช็คก่อนว่าใน Build Settings มีฉากลำดับถัดไปอยู่จริงไหม (ป้องกันเกมค้างถ้าถึงฉากสุดท้ายแล้ว)
            if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            {
                // โหลดฉากลำดับถัดไป
                SceneManager.LoadScene(nextSceneIndex);
            }
            else
            {
                Debug.LogWarning("ไม่มีฉากถัดไปใน Build Settings แล้ว! (นี่คือฉากสุดท้าย)");
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;
            Debug.Log("อยู่หน้าประตูแล้ว กด E เพื่อไปฉากถัดไป");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
        }
    }
}