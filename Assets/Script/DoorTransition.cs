using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorTransition : MonoBehaviour
{
    public string nextSceneName;
    public string targetSpawnID;
    public static string NextSpawnPointID;

    private bool isPlayerAtDoor = false;

    // เพิ่มตัวแปรนี้เข้ามาเพื่อล็อคการกดปุ่มซ้ำ
    private bool isTransitioning = false;

    void Update()
    {
        // เพิ่มเงื่อนไขว่าต้อง "ไม่ได้กำลังวาร์ปอยู่ (!isTransitioning)" ถึงจะกดได้
        if (isPlayerAtDoor && Input.GetKeyDown(KeyCode.E) && !isTransitioning)
        {
            isTransitioning = true; // ล็อคปุ่มทันทีที่กดครั้งแรก (กด E รัวๆ จะไม่มีผลแล้ว)

            NextSpawnPointID = targetSpawnID;
            SceneManager.LoadScene(nextSceneName);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerAtDoor = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerAtDoor = false;
        }
    }
}