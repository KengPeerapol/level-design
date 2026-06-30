using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitDoor : MonoBehaviour
{
    [Header("Exit Door Settings")]
    [Tooltip("ใส่ชื่อ Scene ถัดไป หรือ Scene เมนูหลักที่ต้องการกลับไป")]
    public string nextSceneName;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // เช็คว่าคนที่เดินเข้าประตูทางออกคือ Player หรือไม่
        if (other.CompareTag("Player"))
        {
            // ถ้าใช่ ให้โหลด Scene ถัดไปทันที
            SceneManager.LoadScene(nextSceneName);
        }
    }
}