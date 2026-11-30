
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ArtifactCollector : MonoBehaviour
{
    [Header("Collection Settings")]
    public KeyCode collectKey = KeyCode.E;

    [Header("UI Prompt (Optional)")]
    public TMP_Text promptText;

    private readonly HashSet<ArtifactCollectible> nearbyArtifacts =
        new HashSet<ArtifactCollectible>();

    private void Start()
    {
        if (promptText != null)
            promptText.gameObject.SetActive(false);
    }

    private void Update()
    {
        nearbyArtifacts.RemoveWhere(
            artifact => artifact == null
        );

        ArtifactCollectible nearestArtifact =
            GetNearestArtifact();

        bool canCollect = nearestArtifact != null;

        if (promptText != null)
        {
            promptText.gameObject.SetActive(canCollect);

            if (canCollect)
            {
                promptText.text =
                    "Press " + collectKey +
                    " to collect " +
                    nearestArtifact.artifactName;
            }
        }

        if (canCollect && Input.GetKeyDown(collectKey))
        {
            nearestArtifact.Collect();
            nearbyArtifacts.Remove(nearestArtifact);
        }
    }

    private ArtifactCollectible GetNearestArtifact()
    {
        ArtifactCollectible nearest = null;
        float nearestDistance = float.MaxValue;

        foreach (ArtifactCollectible artifact in nearbyArtifacts)
        {
            if (artifact == null || artifact.IsCollected)
                continue;

            Vector3 a = transform.position;
            Vector3 b = artifact.transform.position;

            a.y = 0f;
            b.y = 0f;

            float distance = Vector3.Distance(a, b);

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = artifact;
            }
        }

        return nearest;
    }

    private void OnTriggerEnter(Collider other)
    {
        ArtifactCollectible artifact =
            other.GetComponentInParent<ArtifactCollectible>();

        if (artifact != null && !artifact.IsCollected)
        {
            nearbyArtifacts.Add(artifact);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        ArtifactCollectible artifact =
            other.GetComponentInParent<ArtifactCollectible>();

        if (artifact != null)
        {
            nearbyArtifacts.Remove(artifact);
        }
    }

    private void OnDisable()
    {
        nearbyArtifacts.Clear();

        if (promptText != null)
            promptText.gameObject.SetActive(false);
    }
}
