
using System.Collections;
using UnityEngine;

public class MissionObjectHealth : MonoBehaviour
{
    [Header("Mission Object Settings")]
    public string objectName = "Goblin Tower";

    [Header("Health")]
    public float maxHealth = 200f;

    [Header("Hit Flash")]
    public float flashDuration = 0.08f;

    [Header("Hit Bounce")]
    public float bounceHeight = 0.15f;
    public float bounceDuration = 0.18f;

    [Header("Physics Bounce (Optional)")]
    public bool usePhysicsBounce = false;
    public Rigidbody objectRigidbody;
    public float bounceForce = 2f;

    [Header("Death Explosion")]
    public GameObject deathEffectPrefab;
    public Vector3 deathEffectOffset = new Vector3(0f, 0.5f, 0f);
    public float deathEffectLifetime = 4f;

    [Header("Sound Effects")]
    public AudioSource audioSource;

    [Header("Hit Sound")]
    public AudioClip hitSound;
    [Range(0f, 1f)]
    public float hitVolume = 0.8f;

    [Header("Death Sound")]
    public AudioClip deathSound;
    [Range(0f, 1f)]
    public float deathVolume = 1f;

    [Header("Mission Clear Delay")]
    public float missionClearDelay = 5f;

    private float currentHealth;
    private bool isDestroyed;

    private Renderer[] objectRenderers;
    private Collider[] objectColliders;

    private string[][] colorProperties;
    private Color[][] originalColors;

    private Vector3 originalLocalPosition;

    private Coroutine flashCoroutine;
    private Coroutine bounceCoroutine;

    public float CurrentHealth => currentHealth;
    public bool IsDestroyed => isDestroyed;

    private void Awake()
    {
        maxHealth = Mathf.Max(1f, maxHealth);

        currentHealth = maxHealth;
        isDestroyed = false;

        originalLocalPosition = transform.localPosition;

        if (objectRigidbody == null)
            objectRigidbody = GetComponent<Rigidbody>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        objectColliders = GetComponentsInChildren<Collider>(true);

        SetupRenderers();
    }

    // เก็บข้อมูล Renderer และสีต้นฉบับ
    private void SetupRenderers()
    {
        objectRenderers = GetComponentsInChildren<Renderer>(true);

        colorProperties = new string[objectRenderers.Length][];
        originalColors = new Color[objectRenderers.Length][];

        for (int i = 0; i < objectRenderers.Length; i++)
        {
            Material[] materials = objectRenderers[i].sharedMaterials;

            colorProperties[i] = new string[materials.Length];
            originalColors[i] = new Color[materials.Length];

            for (int j = 0; j < materials.Length; j++)
            {
                Material mat = materials[j];

                if (mat == null)
                    continue;

                if (mat.HasProperty("_BaseColor"))
                {
                    colorProperties[i][j] = "_BaseColor";
                    originalColors[i][j] = mat.GetColor("_BaseColor");
                }
                else if (mat.HasProperty("_Color"))
                {
                    colorProperties[i][j] = "_Color";
                    originalColors[i][j] = mat.GetColor("_Color");
                }
            }
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDestroyed || damage <= 0f)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(0f, currentHealth);

        Debug.Log(
            objectName + " HP: " +
            currentHealth + "/" + maxHealth
        );

        if (currentHealth <= 0f)
        {
            DestroyMissionObject();
            return;
        }

        PlayHitFeedback();
    }

    private void PlayHitFeedback()
    {
        PlaySound(hitSound, hitVolume);

        StartWhiteFlash();
        PlayBounce();
    }

    // เล่นเสียง
    private void PlaySound(AudioClip clip, float volume)
    {
        if (clip == null)
            return;

        if (audioSource != null)
        {
            audioSource.PlayOneShot(clip, volume);
        }
        else
        {
            AudioSource.PlayClipAtPoint(
                clip,
                transform.position,
                volume
            );
        }
    }

    // White Flash
    private void StartWhiteFlash()
    {
        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(WhiteFlashRoutine());
    }

    private IEnumerator WhiteFlashRoutine()
    {
        for (int i = 0; i < objectRenderers.Length; i++)
        {
            Renderer rend = objectRenderers[i];

            if (rend == null)
                continue;

            for (int j = 0; j < colorProperties[i].Length; j++)
            {
                string property = colorProperties[i][j];

                if (string.IsNullOrEmpty(property))
                    continue;

                MaterialPropertyBlock block = new MaterialPropertyBlock();

                rend.GetPropertyBlock(block, j);
                block.SetColor(property, Color.white);
                rend.SetPropertyBlock(block, j);
            }
        }

        yield return new WaitForSeconds(flashDuration);

        for (int i = 0; i < objectRenderers.Length; i++)
        {
            Renderer rend = objectRenderers[i];

            if (rend == null)
                continue;

            for (int j = 0; j < colorProperties[i].Length; j++)
            {
                string property = colorProperties[i][j];

                if (string.IsNullOrEmpty(property))
                    continue;

                MaterialPropertyBlock block = new MaterialPropertyBlock();

                rend.GetPropertyBlock(block, j);
                block.SetColor(property, originalColors[i][j]);
                rend.SetPropertyBlock(block, j);
            }
        }

        flashCoroutine = null;
    }

    // Bounce
    private void PlayBounce()
    {
        if (usePhysicsBounce &&
            objectRigidbody != null &&
            !objectRigidbody.isKinematic)
        {
            objectRigidbody.AddForce(
                Vector3.up * bounceForce,
                ForceMode.Impulse
            );

            return;
        }

        if (bounceCoroutine != null)
            StopCoroutine(bounceCoroutine);

        bounceCoroutine = StartCoroutine(BounceRoutine());
    }

    private IEnumerator BounceRoutine()
    {
        if (bounceDuration <= 0f)
            yield break;

        float elapsed = 0f;

        while (elapsed < bounceDuration)
        {
            float progress = elapsed / bounceDuration;

            float bounceAmount =
                Mathf.Sin(progress * Mathf.PI) * bounceHeight;

            transform.localPosition =
                originalLocalPosition +
                Vector3.up * bounceAmount;

            elapsed += Time.deltaTime;

            yield return null;
        }

        transform.localPosition = originalLocalPosition;

        bounceCoroutine = null;
    }

    // Mission Object ถูกทำลาย
    private void DestroyMissionObject()
    {
        if (isDestroyed)
            return;

        isDestroyed = true;

        Debug.Log(objectName + " ถูกทำลายแล้ว!");

        // สร้าง Effect ระเบิดทันที
        SpawnDeathEffect();

        // เล่นเสียงตอนถูกทำลาย
        PlaySound(deathSound, deathVolume);

        // ปิด Renderer เพื่อซ่อน Object
        foreach (Renderer rend in objectRenderers)
        {
            if (rend != null)
                rend.enabled = false;
        }

        // ปิด Collider ป้องกันการชนเพิ่มเติม
        foreach (Collider col in objectColliders)
        {
            if (col != null)
                col.enabled = false;
        }

        // เริ่มนับเวลาก่อนแจ้ง Mission Clear
        StartCoroutine(MissionClearSequence());
    }

    // รอก่อนแจ้ง GameManager
    private IEnumerator MissionClearSequence()
    {
        Debug.Log(
            "กำลังรอ " + missionClearDelay +
            " วินาที ก่อนตรวจสอบ Mission Clear..."
        );

        yield return new WaitForSecondsRealtime(
            Mathf.Max(0f, missionClearDelay)
        );

        if (GameManager.Instance != null)
        {
            GameManager.Instance.MissionObjectDestroyed();
        }
        else
        {
            Debug.LogWarning("ไม่พบ GameManager ใน Scene นี้");
        }

        // ลบ Mission Object หลังแจ้ง GameManager
        Destroy(gameObject);
    }

    // สร้าง Effect แยกจาก Object
    private void SpawnDeathEffect()
    {
        if (deathEffectPrefab == null)
            return;

        Vector3 effectPosition =
            transform.position + deathEffectOffset;

        GameObject effect = Instantiate(
            deathEffectPrefab,
            effectPosition,
            transform.rotation
        );

        effect.transform.SetParent(null);

        if (deathEffectLifetime > 0f)
            Destroy(effect, deathEffectLifetime);
    }
}
