using UnityEngine;

public class TankController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float rotateSpeed = 80f;

    [Header("Rotation")]
    public float stoppedTurnDelay = 1f;

    [Header("Stopped Turn Acceleration")]
    public float turnAccelerationTime = 2f;

    private float stoppedTimer = 0f;
    private float currentStoppedRotateSpeed = 0f;

    void Update()
    {
        float moveInput = Input.GetAxis("Vertical");

        float rotateInput = Input.GetAxis("Horizontal");

        if (moveInput != 0)
        {
            transform.Translate(Vector3.forward *moveInput *moveSpeed *Time.deltaTime);
        }

        if (moveInput != 0)
        {
            stoppedTimer = 0f;
            currentStoppedRotateSpeed = 0f;

            transform.Rotate(Vector3.up * rotateInput * rotateSpeed * Time.deltaTime);
        }
        else
        {
            if (rotateInput != 0)
            {
                stoppedTimer += Time.deltaTime;

                if (stoppedTimer < stoppedTurnDelay)
                {
                    currentStoppedRotateSpeed = 0f;
                }

                /*if (stoppedTimer >= stoppedTurnDelay)
                {
                    transform.Rotate(Vector3.up *rotateInput * rotateSpeed *Time.deltaTime);
                }*/
                else
                {
                    float accelerationTimer = stoppedTimer - stoppedTurnDelay;

                    float accelerationProgress = accelerationTimer / turnAccelerationTime;

                    accelerationProgress = Mathf.Clamp01(accelerationProgress);

                    currentStoppedRotateSpeed = Mathf.Lerp(0f,rotateSpeed,accelerationProgress);

                    transform.Rotate(Vector3.up * rotateInput * currentStoppedRotateSpeed * Time.deltaTime);
                }
            }
        
            else
            {
                stoppedTimer = 0f;
                currentStoppedRotateSpeed = 0f;
            }
        }
    }
}
