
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

    [Header("Engine Sound")]
    public AudioSource engineAudio;
    public float engineVolume = 0.5f;
    public float enginePitchMin = 0.8f;
    public float enginePitchMax = 1.3f;
    public float enginePitchChangeSpeed = 2f;

    private float stoppedTimer = 0f;
    private float currentStoppedRotateSpeed = 0f;

    void Start()
    {
        if (engineAudio != null)
        {
            engineAudio.loop = true;
            engineAudio.volume = 0f;
            engineAudio.Play();
        }
    }

    void Update()
    {
        float moveInput = Input.GetAxis("Vertical");
        float rotateInput = Input.GetAxis("Horizontal");

        if (moveInput != 0)
        {
            transform.Translate(
                Vector3.forward * moveInput * moveSpeed * Time.deltaTime
            );
        }

        if (moveInput != 0)
        {
            stoppedTimer = 0f;
            currentStoppedRotateSpeed = 0f;

            transform.Rotate(
                Vector3.up * rotateInput * rotateSpeed * Time.deltaTime
            );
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
                else
                {
                    float accelerationTimer =
                        stoppedTimer - stoppedTurnDelay;

                    float accelerationProgress =
                        accelerationTimer / turnAccelerationTime;

                    accelerationProgress = Mathf.Clamp01(accelerationProgress);

                    currentStoppedRotateSpeed = Mathf.Lerp(
                        0f,
                        rotateSpeed,
                        accelerationProgress
                    );

                    transform.Rotate(
                        Vector3.up * rotateInput *
                        currentStoppedRotateSpeed * Time.deltaTime
                    );
                }
            }
            else
            {
                stoppedTimer = 0f;
                currentStoppedRotateSpeed = 0f;
            }
        }

        UpdateEngineSound(moveInput);
    }

    void UpdateEngineSound(float moveInput)
    {
        if (engineAudio == null)
            return;

        float targetVolume = Mathf.Abs(moveInput) > 0.01f
            ? engineVolume
            : 0f;

        float targetPitch = Mathf.Abs(moveInput) > 0.01f
            ? enginePitchMax
            : enginePitchMin;

        engineAudio.volume = Mathf.Lerp(
            engineAudio.volume,
            targetVolume,
            Time.deltaTime * enginePitchChangeSpeed
        );

        engineAudio.pitch = Mathf.Lerp(
            engineAudio.pitch,
            targetPitch,
            Time.deltaTime * enginePitchChangeSpeed
        );
    }
}
