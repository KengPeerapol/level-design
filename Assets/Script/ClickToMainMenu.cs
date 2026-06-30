using UnityEngine;
using UnityEngine.SceneManagement; // ต้องใช้สำหรับโหลดฉาก

public class ClickToMainMenu : MonoBehaviour
{
    [Header("ตั้งค่าฉากเมนูหลัก")]
    [Tooltip("ใส่ชื่อ Scene เมนูหลักของคุณให้ตรงเป๊ะ")]
    public string mainMenuSceneName = "MainMenu";

    void Update()
    {
        // เลข 0 หมายถึง คลิกซ้ายของเมาส์ (หรือการแตะหน้าจอบนมือถือ)
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("มีการคลิกหน้าจอ! กำลังกลับฉากเมนูหลัก: " + mainMenuSceneName);

            // โหลดฉากเมนูหลัก
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }
}