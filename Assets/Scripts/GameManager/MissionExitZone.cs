
using UnityEngine;
using TMPro;
using System.Collections;

public class MissionExitZone : MonoBehaviour
{
    [Header("Warning UI")]
    public TMP_Text warningText;

    [Header("Settings")]
    public float warningDuration = 3f;

    private Coroutine hideCoroutine;

    private void Start()
    {
        if (warningText != null)
        {
            warningText.gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // ตรวจสอบว่าเป็น Player
        if (!other.transform.root.CompareTag("Player"))
            return;

        if (GameManager.Instance == null)
        {
            Debug.LogWarning("ไม่พบ GameManager!");
            return;
        }

        // ตรวจสอบว่าทำลายฐานและ Objective ครบหรือยัง
        if (GameManager.Instance.MissionObjectsRemaining > 0)
        {
            ShowWarning(
                "MISSION INCOMPLETE!\n" +
                "Destroy all enemy bases before extraction!\n" +
                "Remaining: " +
                GameManager.Instance.MissionObjectsRemaining
            );

            return;
        }

        // ตรวจสอบเงื่อนไข Mission ก่อนชนะ
        if (GameManager.Instance.TryCompleteMission())
        {
            Debug.Log("Extraction Successful!");
        }
    }

    private void ShowWarning(string message)
    {
        if (warningText == null)
        {
            Debug.LogWarning(message);
            return;
        }

        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
        }

        warningText.text = message;
        warningText.gameObject.SetActive(true);

        hideCoroutine = StartCoroutine(HideWarning());
    }

    private IEnumerator HideWarning()
    {
        yield return new WaitForSeconds(warningDuration);

        if (warningText != null)
        {
            warningText.gameObject.SetActive(false);
        }

        hideCoroutine = null;
    }
}
