using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null && !string.IsNullOrEmpty(DoorTransition.NextSpawnPointID))
        {
            GameObject spawnPoint = GameObject.Find(DoorTransition.NextSpawnPointID);

            if (spawnPoint != null)
            {
                player.transform.position = spawnPoint.transform.position;

                // [เพิ่มบรรทัดนี้] ล้างค่าจุดเกิดทิ้งทันทีที่ดึงตัวละครมาวางเสร็จแล้ว
                // ป้องกันบั๊กการจำค่าข้ามด่านมั่วซั่ว
                DoorTransition.NextSpawnPointID = "";
            }
            else
            {
                Debug.LogWarning("หาจุดเกิดไม่เจอ!: " + DoorTransition.NextSpawnPointID);
            }
        }
    }
}