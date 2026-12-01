
using UnityEngine;

public class TankShootingSystem : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioSource audioSource;

    [Header("Minigun Sound")]
    public AudioClip minigunFireSound;
    [Range(0f, 1f)]
    public float minigunVolume = 0.7f;

    [Header("Cannon Sound")]
    public AudioClip cannonFireSound;
    [Range(0f, 1f)]
    public float cannonVolume = 1f;

    [Header("Minigun - Left Click")]
    public GameObject minigunProjectilePrefab;
    public Transform minigunFirePoint;
    public float minigunCooldown = 0.08f;
    public float minigunDamage = 5f;
    public float minigunSpeed = 35f;

    [Header("Minigun Fire Effect")]
    public GameObject minigunFireEffectPrefab;
    public float minigunEffectLifetime = 0.3f;

    [Header("Tank Cannon - Right Click")]
    public GameObject cannonProjectilePrefab;
    public Transform cannonFirePoint;
    public float cannonCooldown = 1.5f;
    public float cannonDamage = 40f;
    public float cannonSpeed = 20f;

    [Header("Cannon Fire Effect")]
    public GameObject cannonFireEffectPrefab;
    public float cannonEffectLifetime = 1f;

    private float nextMinigunTime;
    private float nextCannonTime;

    private TankHealth playerHealth;
    private GameObject tankOwner;

    private void Awake()
    {
        playerHealth = GetComponentInParent<TankHealth>();

        tankOwner = transform.root.gameObject;

        if (playerHealth != null)
            tankOwner = playerHealth.gameObject;

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (GameManager.Instance != null &&
            (GameManager.Instance.GameEnded ||
             GameManager.Instance.IsPaused))
            return;

        if (playerHealth != null && playerHealth.IsDead)
            return;

        if (Input.GetMouseButton(0) &&
            Time.time >= nextMinigunTime)
        {
            ShootMinigun();
            nextMinigunTime = Time.time + minigunCooldown;
        }

        if (Input.GetMouseButtonDown(1) &&
            Time.time >= nextCannonTime)
        {
            ShootCannon();
            nextCannonTime = Time.time + cannonCooldown;
        }
    }

    private void ShootMinigun()
    {
        if (minigunProjectilePrefab == null ||
            minigunFirePoint == null)
        {
            Debug.LogWarning("ยังไม่ได้ตั้งค่า Minigun Prefab หรือ Fire Point!");
            return;
        }

        GameObject bullet = Instantiate(
            minigunProjectilePrefab,
            minigunFirePoint.position,
            minigunFirePoint.rotation
        );

        TankProjectile projectile =
            bullet.GetComponent<TankProjectile>();

        if (projectile == null)
        {
            Debug.LogError("Minigun Prefab ต้องมี TankProjectile!");
            Destroy(bullet);
            return;
        }

        projectile.damage = minigunDamage;
        projectile.speed = minigunSpeed;
        projectile.targetTag = "Enemy";
        projectile.SetOwner(tankOwner);

        SpawnFireEffect(
            minigunFireEffectPrefab,
            minigunFirePoint,
            minigunEffectLifetime
        );

        PlayFireSound(minigunFireSound, minigunVolume);
    }

    private void ShootCannon()
    {
        if (cannonProjectilePrefab == null ||
            cannonFirePoint == null)
        {
            Debug.LogWarning("ยังไม่ได้ตั้งค่า Cannon Prefab หรือ Fire Point!");
            return;
        }

        GameObject shell = Instantiate(
            cannonProjectilePrefab,
            cannonFirePoint.position,
            cannonFirePoint.rotation
        );

        TankShellProjectile projectile =
            shell.GetComponent<TankShellProjectile>();

        if (projectile == null)
        {
            Debug.LogError("Cannon Prefab ต้องมี TankShellProjectile!");
            Destroy(shell);
            return;
        }

        projectile.damage = cannonDamage;
        projectile.speed = cannonSpeed;
        projectile.SetOwner(tankOwner);

        SpawnFireEffect(
            cannonFireEffectPrefab,
            cannonFirePoint,
            cannonEffectLifetime
        );

        PlayFireSound(cannonFireSound, cannonVolume);
    }

    private void PlayFireSound(AudioClip clip, float volume)
    {
        if (audioSource == null || clip == null)
            return;

        audioSource.PlayOneShot(clip, volume);
    }

    private void SpawnFireEffect(
        GameObject effectPrefab,
        Transform firePoint,
        float lifetime)
    {
        if (effectPrefab == null || firePoint == null)
            return;

        GameObject effect = Instantiate(
            effectPrefab,
            firePoint.position,
            firePoint.rotation
        );

        if (lifetime > 0f)
            Destroy(effect, lifetime);
    }
}
