
using UnityEngine;

public class PlayerItemHolder : MonoBehaviour
{
    [Header("Pickup Settings")]
    public Transform holdPoint;
    public float interactionRadius = 3.5f;
    public KeyCode interactKey = KeyCode.E;

    [Header("Current Item")]
    public HoldableItem currentItem;

    private void Update()
    {
        if (Input.GetKeyDown(interactKey))
        {
            Interact();
        }
    }

    private void Interact()
    {
        // ถ้ามีของอยู่แล้ว ให้ลองส่งของก่อน
        if (currentItem != null)
        {
            ExitDeliveryZone exit = FindNearbyExit();

            if (exit != null)
            {
                exit.DeliverItem(this);
            }
            else
            {
                Debug.Log("ยังไม่อยู่ใกล้จุดส่งของ!");
            }

            return;
        }

        // ถ้ายังไม่มีของ ให้ค้นหา Item
        HoldableItem item = FindNearbyItem();

        if (item == null)
        {
            Debug.Log("ไม่พบ Item ในระยะเก็บ!");
            return;
        }

        if (holdPoint == null)
        {
            Debug.LogError("กรุณากำหนด HoldPoint ใน Inspector!");
            return;
        }

        currentItem = item;
        currentItem.PickUp(holdPoint);

        Debug.Log("เก็บ Item สำเร็จ!");
    }

    private HoldableItem FindNearbyItem()
    {
        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            interactionRadius,
            ~0,
            QueryTriggerInteraction.Collide
        );

        HoldableItem nearestItem = null;
        float nearestDistance = float.MaxValue;

        foreach (Collider hit in hits)
        {
            HoldableItem item = hit.GetComponentInParent<HoldableItem>();

            if (item == null || item.IsDelivered)
                continue;

            float distance = Vector3.Distance(
                transform.position,
                item.transform.position
            );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestItem = item;
            }
        }

        return nearestItem;
    }

    private ExitDeliveryZone FindNearbyExit()
    {
        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            interactionRadius,
            ~0,
            QueryTriggerInteraction.Collide
        );

        foreach (Collider hit in hits)
        {
            ExitDeliveryZone exit =
                hit.GetComponentInParent<ExitDeliveryZone>();

            if (exit != null)
                return exit;
        }

        return null;
    }

    public void ClearItem()
    {
        currentItem = null;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}
