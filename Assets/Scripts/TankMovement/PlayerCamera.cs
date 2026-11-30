
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target;
    public Vector3 targetOffset = new Vector3(0f, 0.5f, 0f);

    [Header("Camera Angle")]
    [Range(0f, 90f)]
    public float cameraAngle = 75f;

    [Header("Camera Distance")]
    public float cameraDistance = 30f;
    public float minDistance = 15f;
    public float maxDistance = 45f;

    [Header("Zoom")]
    public float zoomSpeed = 2f;

    [Header("Smooth")]
    public float followSpeed = 8f;

    [Header("Edge Scrolling")]
    public bool edgeScrolling = true;
    public float edgeSize = 30f;
    public float edgeScrollSpeed = 12f;

    [Header("Camera Bounds")]
    public float maxCameraOffset = 30f;

    [Header("Auto Return")]
    public bool autoReturn = true;
    public float returnDelay = 2f;
    public float returnSpeed = 3f;

    [Header("Tank Movement Detection")]
    public bool returnWhenTankMoves = true;
    public float movementThreshold = 0.01f;

    private Vector3 cameraOffset;
    private Vector3 lastTankPosition;
    private float idleTimer;

    private void Start()
    {
        cameraDistance = Mathf.Clamp(
            cameraDistance,
            minDistance,
            maxDistance
        );

        transform.rotation = Quaternion.Euler(cameraAngle, 0f, 0f);

        if (target != null)
        {
            lastTankPosition = target.position;
            SnapCameraToTarget();
        }
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        bool cameraMoved = HandleEdgeScrolling();

        HandleZoom();
        DetectTankMovement();
        HandleAutoReturn(cameraMoved);
        FollowTarget();
    }

    private bool HandleEdgeScrolling()
    {
        if (!edgeScrolling)
            return false;

        Vector3 moveDirection = Vector3.zero;
        Vector3 mousePosition = Input.mousePosition;

        // ตรวจสอบขอบซ้ายและขวา
        if (mousePosition.x <= edgeSize)
            moveDirection.x -= 1f;

        if (mousePosition.x >= Screen.width - edgeSize)
            moveDirection.x += 1f;

        // ตรวจสอบขอบบนและล่าง
        if (mousePosition.y <= edgeSize)
            moveDirection.y -= 1f;

        if (mousePosition.y >= Screen.height - edgeSize)
            moveDirection.y += 1f;

        if (moveDirection == Vector3.zero)
            return false;

        // ใช้ทิศทางของกล้องบนระนาบพื้น
        Vector3 cameraRight =
            Vector3.ProjectOnPlane(transform.right, Vector3.up).normalized;

        Vector3 cameraForward =
            Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;

        if (cameraForward.sqrMagnitude < 0.001f)
            cameraForward = Vector3.forward;

        // แปลงทิศทางเมาส์เป็นทิศทางในโลก 3D
        Vector3 worldMoveDirection =
            cameraRight * moveDirection.x +
            cameraForward * moveDirection.y;

        worldMoveDirection.Normalize();

        cameraOffset +=
            worldMoveDirection * edgeScrollSpeed * Time.deltaTime;

        // จำกัดขอบเขตการเลื่อนกล้อง
        cameraOffset.x = Mathf.Clamp(
            cameraOffset.x,
            -maxCameraOffset,
            maxCameraOffset
        );

        cameraOffset.z = Mathf.Clamp(
            cameraOffset.z,
            -maxCameraOffset,
            maxCameraOffset
        );

        idleTimer = 0f;

        return true;
    }

    private void HandleZoom()
    {
        float scroll = Input.mouseScrollDelta.y;

        if (Mathf.Abs(scroll) < 0.01f)
            return;

        cameraDistance -= scroll * zoomSpeed;

        cameraDistance = Mathf.Clamp(
            cameraDistance,
            minDistance,
            maxDistance
        );

        idleTimer = 0f;
    }

    private void DetectTankMovement()
    {
        Vector3 movement = target.position - lastTankPosition;

        if (movement.magnitude > movementThreshold &&
            returnWhenTankMoves)
        {
            idleTimer = 0f;
        }

        lastTankPosition = target.position;
    }

    private void HandleAutoReturn(bool cameraMoved)
    {
        if (!autoReturn || cameraMoved)
            return;

        idleTimer += Time.deltaTime;

        if (idleTimer >= returnDelay)
        {
            cameraOffset = Vector3.Lerp(
                cameraOffset,
                Vector3.zero,
                returnSpeed * Time.deltaTime
            );

            if (cameraOffset.magnitude < 0.01f)
                cameraOffset = Vector3.zero;
        }
    }

    private void FollowTarget()
    {
        Vector3 focusPosition =
            target.position + targetOffset + cameraOffset;

        float angleRad = cameraAngle * Mathf.Deg2Rad;

        float horizontalDistance =
            cameraDistance * Mathf.Cos(angleRad);

        float verticalDistance =
            cameraDistance * Mathf.Sin(angleRad);

        Vector3 desiredPosition = focusPosition + new Vector3(
            0f,
            verticalDistance,
            -horizontalDistance
        );

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            followSpeed * Time.deltaTime
        );

        // ล็อกมุมกล้อง ไม่หมุนตาม Tank
        transform.rotation = Quaternion.Euler(cameraAngle, 0f, 0f);
    }

    private void SnapCameraToTarget()
    {
        Vector3 focusPosition =
            target.position + targetOffset + cameraOffset;

        float angleRad = cameraAngle * Mathf.Deg2Rad;

        float horizontalDistance =
            cameraDistance * Mathf.Cos(angleRad);

        float verticalDistance =
            cameraDistance * Mathf.Sin(angleRad);

        transform.position = focusPosition + new Vector3(
            0f,
            verticalDistance,
            -horizontalDistance
        );

        transform.rotation = Quaternion.Euler(cameraAngle, 0f, 0f);
    }
}
