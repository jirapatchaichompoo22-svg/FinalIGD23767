
using UnityEngine;

public class ArtifactCollectible : MonoBehaviour
{
    [Header("Artifact Settings")]
    public string artifactName = "Ancient Artifact";

    [Header("Idle Animation")]
    [Tooltip("ความเร็วในการหมุนรอบตัวเอง")]
    public float rotationSpeed = 60f;

    [Tooltip("ระยะความสูงในการลอยขึ้นลง")]
    public float floatHeight = 0.4f;

    [Tooltip("ความเร็วในการลอยขึ้นลง")]
    public float floatSpeed = 2f;

    [Header("Pickup Effects")]
    public GameObject pickupEffectPrefab;
    public AudioClip pickupSound;

    [Range(0f, 1f)]
    public float soundVolume = 1f;

    private bool isCollected;

    private Vector3 startPosition;

    public bool IsCollected => isCollected;

    private void Start()
    {
        // จำตำแหน่งเริ่มต้นของ Artifact
        startPosition = transform.position;
    }

    private void Update()
    {
        // หยุด Animation เมื่อเก็บ Artifact แล้ว
        if (isCollected)
            return;

        // หมุนรอบแกน Y
        transform.Rotate(
            Vector3.up,
            rotationSpeed * Time.deltaTime,
            Space.World
        );

        // ลอยขึ้นลงจากตำแหน่งเริ่มต้น
        float newY = startPosition.y +
            Mathf.Sin(Time.time * floatSpeed) * floatHeight;

        transform.position = new Vector3(
            startPosition.x,
            newY,
            startPosition.z
        );
    }

    public void Collect()
    {
        if (isCollected)
            return;

        if (ArtifactManager.Instance == null)
        {
            Debug.LogWarning(
                "ArtifactCollectible: ไม่พบ ArtifactManager"
            );
            return;
        }

        isCollected = true;

        // เพิ่มจำนวน Artifact ในระบบ
        ArtifactManager.Instance.CollectArtifact();

        // สร้าง Effect ตอนเก็บ
        if (pickupEffectPrefab != null)
        {
            GameObject effect = Instantiate(
                pickupEffectPrefab,
                transform.position,
                Quaternion.identity
            );

            Destroy(effect, 4f);
        }

        // เล่นเสียงตอนเก็บ
        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(
                pickupSound,
                transform.position,
                soundVolume
            );
        }

        Debug.Log("เก็บ Artifact สำเร็จ: " + artifactName);

        // ลบ Artifact ออกจาก Scene
        Destroy(gameObject);
    }
}
