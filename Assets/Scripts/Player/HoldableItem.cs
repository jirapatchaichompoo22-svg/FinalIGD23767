
using UnityEngine;

public class HoldableItem : MonoBehaviour
{
    private Rigidbody[] rigidbodies;
    private Collider[] colliders;

    public bool IsDelivered { get; private set; }

    private void Awake()
    {
        rigidbodies = GetComponentsInChildren<Rigidbody>();
        colliders = GetComponentsInChildren<Collider>();
    }

    public void PickUp(Transform holdPoint)
    {
        if (IsDelivered || holdPoint == null)
            return;

        // ปิดการทำงานของฟิสิกส์
        foreach (Rigidbody rb in rigidbodies)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        // ปิด Collider เพื่อไม่ให้ชนกับรถถัง
        foreach (Collider col in colliders)
        {
            col.enabled = false;
        }

        // ย้าย Item ไปอยู่กับ HoldPoint
        transform.SetParent(holdPoint);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        Debug.Log("Item attached to HoldPoint!");
    }

    public void Deliver(Transform deliveryPoint)
    {
        if (IsDelivered || deliveryPoint == null)
            return;

        transform.SetParent(null);
        transform.position = deliveryPoint.position;
        transform.rotation = deliveryPoint.rotation;

        IsDelivered = true;

        Debug.Log("Item Delivered!");
    }
}
