
using UnityEngine;
using UnityEngine.UI;

public class EnemyhealthBar : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float health;

    [Header("HP Bar Sliders")]
    public Slider healthSlider;
    public Slider easeHealthSlider;

    [Header("Ease HP Settings")]
    public float easeSpeed = 20f;

    [Header("Death Effect")]
    public GameObject deathEffectPrefab;
    public Vector3 deathEffectOffset = new Vector3(0f, 0.5f, 0f);
    public float deathEffectLifetime = 4f;

    private bool isDead = false;
    public bool IsDead => isDead;

    private void Start()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        health = maxHealth;

        SetupSlider(healthSlider);
        SetupSlider(easeHealthSlider);
    }

    private void SetupSlider(Slider slider)
    {
        if (slider == null) return;

        slider.minValue = 0f;
        slider.maxValue = maxHealth;
        slider.value = maxHealth;
    }

    private void Update()
    {
        if (healthSlider != null)
            healthSlider.value = health;

        if (easeHealthSlider != null)
        {
            easeHealthSlider.value = Mathf.MoveTowards(
                easeHealthSlider.value,
                health,
                easeSpeed * Time.deltaTime
            );
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        health = Mathf.Clamp(health - damage, 0f, maxHealth);

        Debug.Log(
            gameObject.name + " HP: " +
            health + "/" + maxHealth
        );

        if (health <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log(gameObject.name + " ถูกกำจัดแล้ว!");

        // สร้าง Effect ก่อนลบ Enemy
        if (deathEffectPrefab != null)
        {
            GameObject effect = Instantiate(
                deathEffectPrefab,
                transform.position + deathEffectOffset,
                Quaternion.identity
            );

            // ลบ Effect หลังเล่นจบ
            if (deathEffectLifetime > 0f)
                Destroy(effect, deathEffectLifetime);
        }

        // แจ้ง GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.EnemyKilled();
        }

        // ลบ Enemy ทันที
        Destroy(gameObject);
    }
}
