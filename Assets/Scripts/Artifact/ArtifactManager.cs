
using UnityEngine;
using TMPro;

public class ArtifactManager : MonoBehaviour
{
    public static ArtifactManager Instance { get; private set; }

    [Header("Artifact UI")]
    [Tooltip("ข้อความแสดงจำนวน Artifact ที่เก็บได้")]
    public TMP_Text artifactCountText;

    [Tooltip("ข้อความเมื่อเก็บ Artifact ครบทั้งหมด")]
    public TMP_Text completionText;

    [Header("Artifact Count")]
    [SerializeField] private int totalArtifacts;
    [SerializeField] private int collectedArtifacts;

    public int TotalArtifacts => totalArtifacts;
    public int CollectedArtifacts => collectedArtifacts;

    public bool AllArtifactsCollected =>
        totalArtifacts > 0 &&
        collectedArtifacts >= totalArtifacts;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        // ค้นหา Artifact ทั้งหมดที่ Active อยู่ใน Scene
        ArtifactCollectible[] artifacts =
            FindObjectsByType<ArtifactCollectible>(
                FindObjectsInactive.Exclude
            );

        totalArtifacts = artifacts.Length;
        collectedArtifacts = 0;

        // ซ่อนข้อความเก็บ Artifact ครบตอนเริ่มเกม
        if (completionText != null)
        {
            completionText.gameObject.SetActive(false);
        }

        UpdateUI();

        if (totalArtifacts == 0)
        {
            Debug.LogWarning(
                "ArtifactManager: ไม่พบ Artifact ใน Scene"
            );
        }
        else
        {
            Debug.Log(
                "พบ Artifact ทั้งหมด " +
                totalArtifacts + " ชิ้น"
            );
        }
    }

    // เรียกเมื่อผู้เล่นเก็บ Artifact
    public void CollectArtifact()
    {
        if (AllArtifactsCollected)
            return;

        collectedArtifacts++;

        collectedArtifacts = Mathf.Clamp(
            collectedArtifacts,
            0,
            totalArtifacts
        );

        UpdateUI();

        Debug.Log(
            "Artifact: " +
            collectedArtifacts + " / " +
            totalArtifacts
        );

        // ตรวจสอบว่าเก็บครบทั้งหมดหรือยัง
        if (AllArtifactsCollected)
        {
            CompleteArtifactMission();
        }
    }

    // อัปเดตข้อความจำนวน Artifact
    private void UpdateUI()
    {
        if (artifactCountText == null)
            return;

        if (AllArtifactsCollected)
        {
            // เมื่อเก็บครบ เปลี่ยนเป็น Complete
            artifactCountText.text = "Artifact: Complete";
        }
        else
        {
            // แสดงจำนวน Artifact ตามปกติ
            artifactCountText.text =
                "Artifact: " +
                collectedArtifacts + " / " +
                totalArtifacts;
        }
    }

    // เมื่อเก็บ Artifact ครบทั้งหมด
    private void CompleteArtifactMission()
    {
        // แสดงข้อความ Complete บน Artifact Count
        UpdateUI();

        // แสดงข้อความเสริม ถ้ามีการกำหนดไว้ใน Inspector
        if (completionText != null)
        {
            completionText.text = "All Artifacts Collected!";
            completionText.gameObject.SetActive(true);
        }

        Debug.Log("เก็บ Artifact ครบทั้งหมดแล้ว!");

        // แจ้ง GameManager ว่าเก็บ Artifact ครบแล้ว
        // GameManager จะตรวจสอบ Objective อื่นก่อนให้ชนะ
       // if (GameManager.Instance != null)
       // {
       //     GameManager.Instance.CompleteArtifactObjective();
       // }
       // else
       // {
        //    Debug.LogWarning(
        //        "ArtifactManager: ไม่พบ GameManager ใน Scene"
        //    );
        //}
    }

    // รีเซ็ตจำนวน Artifact
    public void ResetArtifactCount()
    {
        collectedArtifacts = 0;
        UpdateUI();

        if (completionText != null)
        {
            completionText.gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
