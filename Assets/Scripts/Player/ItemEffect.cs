
using UnityEngine;

public class ItemEffect : MonoBehaviour
{
    [Header("Rotation")]
    public Vector3 rotationSpeed = new Vector3(0, 100, 0);

    [Header("Scale Effect")]
    public float scaleAmount = 0.15f;
    public float scaleSpeed = 2f;

    [Header("Glow Effect")]
    public Color glowColor = Color.cyan;
    public float minGlow = 1f;
    public float maxGlow = 4f;
    public float glowSpeed = 3f;

    private Vector3 originalScale;
    private Renderer[] renderers;
    private Material[] materials;

    void Start()
    {
        originalScale = transform.localScale;

        renderers = GetComponentsInChildren<Renderer>();

        // สร้าง Material Instance แยกจากต้นฉบับ
        materials = new Material[renderers.Length];

        for (int i = 0; i < renderers.Length; i++)
        {
            materials[i] = renderers[i].material;

            materials[i].EnableKeyword("_EMISSION");
        }
    }

    void Update()
    {
        RotateObject();
        ScaleObject();
        GlowObject();
    }

    // หมุน Object
    void RotateObject()
    {
        transform.Rotate(
            rotationSpeed * Time.deltaTime,
            Space.Self
        );
    }

    // ขยายและย่อ Object
    void ScaleObject()
    {
        float scale = 1f + Mathf.Sin(Time.time * scaleSpeed) * scaleAmount;

        transform.localScale = originalScale * scale;
    }

    // เรืองแสงวิบวับ
    void GlowObject()
    {
        float glow = Mathf.Lerp(
            minGlow,
            maxGlow,
            (Mathf.Sin(Time.time * glowSpeed) + 1f) / 2f
        );

        for (int i = 0; i < materials.Length; i++)
        {
            if (materials[i].HasProperty("_EmissionColor"))
            {
                materials[i].SetColor(
                    "_EmissionColor",
                    glowColor * glow
                );
            }
        }
    }
}
