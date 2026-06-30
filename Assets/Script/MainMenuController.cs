using UnityEngine;
using UnityEngine.SceneManagement; // จำเป็นสำหรับการเปลี่ยนฉาก

public class MainMenuController : MonoBehaviour
{
    [Header("ตั้งค่าชื่อฉากที่ต้องการให้เริ่มเล่น")]
    [Tooltip("ใส่ชื่อ Scene ด่านแรกของคุณให้ตรงเป๊ะ")]
    public string firstLevelName = "Level1";

    // ฟังก์ชันนี้จะถูกเรียกใช้เมื่อผู้เล่นกดปุ่ม "Start Game"
    public void StartGame()
    {
        Debug.Log("เริ่มเกม! กำลังโหลดฉาก: " + firstLevelName);
        SceneManager.LoadScene(firstLevelName);
    }

    // ฟังก์ชันนี้จะถูกเรียกใช้เมื่อผู้เล่นกดปุ่ม "Quit Game"
    public void QuitGame()
    {
        Debug.Log("ออกจากเกมเรียบร้อย (คำสั่งนี้จะทำงานเมื่อ Build เกมออกไปเล่นจริงเท่านั้น)");

        // สั่งปิดเกม
        Application.Quit();
    }
}