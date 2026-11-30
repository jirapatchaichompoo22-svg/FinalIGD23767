
using UnityEngine;

public class TankHealth : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 100f;
    public bool destroyOnDeath = true;

    [Header("Hit Effect")]
    public GameObject hitEffectPrefab;
    public Vector3 hitEffectOffset = new Vector3(0f, 0.5f, 0f);
    public float hitEffectLifetime = 2f;

    [Header("Death Effect")]
    public GameObject deathEffectPrefab;
    public Vector3 deathEffectOffset = new Vector3(0f, 0.5f, 0f);
    public float deathEffectLifetime = 4f;

    [Header("Sound Effects")]
    public AudioClip hitSound;
    public AudioClip deathSound;

    [Range(0f, 1f)]
    public float soundVolume = 1f;

    public float CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }

    private AudioSource audioSource;

    private void Awake()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        CurrentHealth = maxHealth;
        IsDead = false;

        audioSource = GetComponent<AudioSource>();
    }

    public void TakeDamage(float damage)
    {
        if (IsDead || damage <= 0f)
            return;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - damage);

        Debug.Log(
            gameObject.name + " HP: " +
            CurrentHealth + "/" + maxHealth
        );

        if (CurrentHealth <= 0f)
        {
            Die();
            return;
        }

        SpawnEffect(
            hitEffectPrefab,
            transform.position + hitEffectOffset,
            hitEffectLifetime
        );

        PlaySound(hitSound);
    }

    private void Die()
    {
        if (IsDead)
            return;

        IsDead = true;

        // เก็บตำแหน่งก่อนลบ Object
        Vector3 deathPosition = transform.position + deathEffectOffset;

        // สร้าง Effect แยกออกจาก Enemy
        SpawnEffect(
            deathEffectPrefab,
            deathPosition,
            deathEffectLifetime
        );

        // เล่นเสียงตาย
        PlayDeathSoundAtPosition();

        // แจ้ง GameManager
        if (CompareTag("Player"))
        {
            if (GameManager.Instance != null)
                GameManager.Instance.PlayerDied();
        }
        else if (CompareTag("Enemy"))
        {
            if (GameManager.Instance != null)
                GameManager.Instance.EnemyKilled();
        }

        Debug.Log(gameObject.name + " ตายแล้ว");

        // ลบ Object ทันที
        if (destroyOnDeath)
        {
            Destroy(gameObject);
        }
    }

    private void SpawnEffect(
        GameObject effectPrefab,
        Vector3 position,
        float lifetime)
    {
        if (effectPrefab == null)
            return;

        GameObject effect = Instantiate(
            effectPrefab,
            position,
            Quaternion.identity
        );

        // Effect ไม่ได้เป็นลูกของ Enemy
        effect.transform.SetParent(null);

        if (lifetime > 0f)
            Destroy(effect, lifetime);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null)
            return;

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();

            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.PlayOneShot(clip, soundVolume);
    }

    private void PlayDeathSoundAtPosition()
    {
        if (deathSound == null)
            return;

        // สร้าง AudioSource แยกเพื่อให้เสียงเล่นต่อได้หลัง Enemy ถูกลบ
        GameObject soundObject = new GameObject("DeathSound");
        soundObject.transform.position = transform.position;

        AudioSource source = soundObject.AddComponent<AudioSource>();
        source.clip = deathSound;
        source.volume = soundVolume;
        source.spatialBlend = 1f;
        source.Play();

        Destroy(soundObject, deathSound.length + 0.1f);
    }
}
