
using UnityEngine;

public class TopDownCam : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Camera View")]
    [Range(20f, 80f)]
    public float cameraAngle = 55f;

    [Tooltip("ระยะกล้อง ยิ่งมากยิ่งเห็นพื้นที่กว้าง")]
    public float cameraDistance = 22f;
    public float minDistance = 12f;
    public float maxDistance = 35f;

    [Header("Camera Follow")]
    public float followSpeed = 8f;

    [Header("Mouse Edge Scrolling")]
    public bool edgeScrolling = true;
    public float edgeSize = 20f;
    public float edgeScrollSpeed = 18f;

    [Header("Middle Mouse Drag")]
    public bool middleMouseDrag = true;
    public float dragSpeed = 0.15f;

    [Header("Camera Bounds")]
    public bool limitCameraMovement = false;
    public Vector2 minBounds = new Vector2(-50f, -50f);
    public Vector2 maxBounds = new Vector2(50f, 50f);

    [Header("Auto Return")]
    public bool autoReturn = false;
    public float returnDelay = 3f;
    public float returnSpeed = 3f;

    private Vector3 panOffset;
    private Vector3 currentPosition;
    private float idleTimer;
    private bool isDragging;
    private Vector3 lastMousePosition;

    private void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (player != null)
                target = player.transform;
        }

        if (target == null)
        {
            Debug.LogWarning("TopDownCam: ไม่พบ Target กรุณาใส่ Player ใน Inspector");
            enabled = false;
            return;
        }

        currentPosition = CalculateCameraPosition();
        transform.position = currentPosition;
        transform.rotation = Quaternion.Euler(cameraAngle, 0f, 0f);
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        HandleZoom();
        HandleEdgeScrolling();
        HandleMiddleMouseDrag();
        HandleAutoReturn();
        FollowTarget();
    }

    private Vector3 CalculateCameraPosition()
    {
        Vector3 focusPosition = target.position + panOffset;
        Quaternion rotation = Quaternion.Euler(cameraAngle, 0f, 0f);

        // วางกล้องด้านหลังและเหนือจุดที่ต้องการมอง
        return focusPosition - rotation * Vector3.forward * cameraDistance;
    }

    private void HandleZoom()
    {
        float scroll = Input.mouseScrollDelta.y;

        if (Mathf.Abs(scroll) > 0.01f)
        {
            cameraDistance -= scroll * 2f;
            cameraDistance = Mathf.Clamp(
                cameraDistance, minDistance, maxDistance);
        }
    }

    private void HandleEdgeScrolling()
    {
        if (!edgeScrolling || isDragging)
            return;

        Vector3 movement = Vector3.zero;
        Vector3 mousePosition = Input.mousePosition;

        if (mousePosition.x >= Screen.width - edgeSize)
            movement.x += 1f;

        if (mousePosition.x <= edgeSize)
            movement.x -= 1f;

        if (mousePosition.y >= Screen.height - edgeSize)
            movement.z += 1f;

        if (mousePosition.y <= edgeSize)
            movement.z -= 1f;

        if (movement.sqrMagnitude > 0f)
        {
            movement.Normalize();

            // เลื่อนตามแกนโลก X/Z เพื่อสำรวจฉาก
            panOffset += movement * edgeScrollSpeed * Time.deltaTime;
            idleTimer = 0f;
        }
    }

    private void HandleMiddleMouseDrag()
    {
        if (!middleMouseDrag)
            return;

        if (Input.GetMouseButtonDown(2))
        {
            isDragging = true;
            lastMousePosition = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(2))
        {
            isDragging = false;
        }

        if (isDragging && Input.GetMouseButton(2))
        {
            Vector3 mouseDelta = Input.mousePosition - lastMousePosition;

            panOffset.x -= mouseDelta.x * dragSpeed;
            panOffset.z -= mouseDelta.y * dragSpeed;

            lastMousePosition = Input.mousePosition;
            idleTimer = 0f;
        }
    }

    private void HandleAutoReturn()
    {
        if (!autoReturn)
            return;

        if (Input.GetMouseButton(2) ||
            (edgeScrolling &&
            (Input.mousePosition.x <= edgeSize ||
             Input.mousePosition.x >= Screen.width - edgeSize ||
             Input.mousePosition.y <= edgeSize ||
             Input.mousePosition.y >= Screen.height - edgeSize)))
        {
            idleTimer = 0f;
            return;
        }

        idleTimer += Time.deltaTime;

        if (idleTimer >= returnDelay)
        {
            panOffset = Vector3.Lerp(
                panOffset,
                Vector3.zero,
                returnSpeed * Time.deltaTime);
        }
    }

    private void FollowTarget()
    {
        if (limitCameraMovement)
        {
            panOffset.x = Mathf.Clamp(
                panOffset.x, minBounds.x - target.position.x,
                maxBounds.x - target.position.x);

            panOffset.z = Mathf.Clamp(
                panOffset.z, minBounds.y - target.position.z,
                maxBounds.y - target.position.z);
        }

        Vector3 desiredPosition = CalculateCameraPosition();

        currentPosition = Vector3.Lerp(
            currentPosition,
            desiredPosition,
            followSpeed * Time.deltaTime);

        transform.position = currentPosition;
        transform.rotation = Quaternion.Euler(cameraAngle, 0f, 0f);
    }
}
