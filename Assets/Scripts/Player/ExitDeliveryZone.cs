
using UnityEngine;

public class ExitDeliveryZone : MonoBehaviour
{
    [Header("Delivery Settings")]
    public Transform deliveryPoint;

    public void DeliverItem(PlayerItemHolder player)
    {
        if (player == null || player.currentItem == null)
        {
            Debug.Log("ไม่มี Item สำหรับส่ง!");
            return;
        }

        if (deliveryPoint == null)
        {
            Debug.LogError("กรุณากำหนด Delivery Point!");
            return;
        }

        // ส่ง Item
        player.currentItem.Deliver(deliveryPoint);
        player.ClearItem();

        Debug.Log("ส่ง Item สำเร็จ!");

        // ตรวจสอบเงื่อนไขภารกิจ
        if (GameManager.Instance != null)
        {
            GameManager.Instance.TryCompleteMission();
        }
        else
        {
            Debug.LogWarning("ไม่พบ GameManager ใน Scene!");
        }
    }
}
