using UnityEngine;

public class TankTurretController : MonoBehaviour
{
    [Header("Turret")]
    public float rotationSpeed = 10f;

    [Header("Stabilizer")]
    public bool hasStabilizer = true;

    public float noStabilizerDelay = 0.3f;

    [Range(0f, 1f)]
    public float noStabilizerFollowStrength = 1f;

    [Header("Stabilizer Assist")]
    [Tooltip("Make Stabilizer Help turret turn with the tank")]
    public bool stabilizerAssist = true;

    [Tooltip("select How effective of the stabilizer")]
    [Range(0f, 1f)]
    public float stabilizerAssistStrength = 1f;

    [Header("Camera")]
    public Camera playerCamera;

    private Transform tankBody;

    private float turretWorldAngle;
    private float lastTankAngle;
    private float tankStoppedTimer;

    void Start()
    {
        tankBody = transform.parent;

        if (tankBody != null)
        {
            lastTankAngle = tankBody.eulerAngles.y;
        }

        turretWorldAngle = transform.eulerAngles.y;
    }

    void LateUpdate()
    {
        if (tankBody == null)
            return;

        float tankRotationDelta = GetTankRotationDelta();

        UpdateTankTimer(tankRotationDelta);

        if (hasStabilizer)
        {
            UpdateWithStabilizer(tankRotationDelta);
        }
        else
        {
            UpdateWithoutStabilizer(tankRotationDelta);
        }
    }
    float GetTankRotationDelta()
    {
        float currentTankAngle = tankBody.eulerAngles.y;

        float delta = Mathf.DeltaAngle(
            lastTankAngle,
            currentTankAngle
        );

        lastTankAngle = currentTankAngle;

        return delta;
    }

    void UpdateTankTimer(float tankRotationDelta)
    {
        if (Mathf.Abs(tankRotationDelta) > 0.01f)
        {
            tankStoppedTimer = 0f;
        }
        else
        {
            tankStoppedTimer += Time.deltaTime;
        }
    }

    void UpdateWithStabilizer(float tankRotationDelta)
    {
        float targetAngle;

        if (!GetMouseTargetAngle(out targetAngle))
            return;

        if (stabilizerAssist &&
            Mathf.Abs(tankRotationDelta) > 0.01f)
        {
            float directionToTarget = Mathf.DeltaAngle(turretWorldAngle,targetAngle);

            bool sameDirection = Mathf.Sign(directionToTarget) == Mathf.Sign(tankRotationDelta);

            if (sameDirection)
            {
                turretWorldAngle += tankRotationDelta * stabilizerAssistStrength;
            }
        }

        turretWorldAngle = Mathf.LerpAngle( turretWorldAngle,targetAngle,rotationSpeed * Time.deltaTime);

        ApplyTurretRotation();
    }
    void UpdateWithoutStabilizer(float tankRotationDelta)
    {
        if (Mathf.Abs(tankRotationDelta) > 0.01f)
        {
            turretWorldAngle +=
                tankRotationDelta *
                noStabilizerFollowStrength;
        }
        
        float targetAngle;

        if (!GetMouseTargetAngle(out targetAngle))
        {
            ApplyTurretRotation();
            return;
        }

        bool tankIsRotating = Mathf.Abs(tankRotationDelta) > 0.01f;

        if (tankIsRotating)
        {
            ApplyTurretRotation();
            return;
        }

        if (tankStoppedTimer < noStabilizerDelay)
        {
            ApplyTurretRotation();
            return;
        }

        turretWorldAngle = Mathf.LerpAngle(turretWorldAngle,targetAngle,rotationSpeed * Time.deltaTime);

        ApplyTurretRotation();
    }
    bool GetMouseTargetAngle(out float targetAngle)
    {
        targetAngle = turretWorldAngle;

        if (playerCamera == null)
            return false;

        Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);

        Plane groundPlane =new Plane(Vector3.up,transform.position);

        float distance;

        if (!groundPlane.Raycast(ray, out distance))
            return false;

        Vector3 targetPoint = ray.GetPoint(distance);

        Vector3 direction = targetPoint - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f)
            return false;

        targetAngle =Mathf.Atan2(direction.x,direction.z) * Mathf.Rad2Deg;

        return true;
    }
    void ApplyTurretRotation()
    {
        transform.rotation = Quaternion.Euler(0f,turretWorldAngle,0f);
    }
}
