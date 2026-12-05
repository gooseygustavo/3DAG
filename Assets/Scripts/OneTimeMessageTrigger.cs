using System.Collections;
using UnityEngine;

public class OneTimeMessageTrigger : MonoBehaviour
{
    [Header("Message Settings")]
    [TextArea]
    [SerializeField] private string messageText = "I shouldn't have gotten rid of my supplies..";
    [SerializeField] private string playerTag = "Player";

    [Header("Optional Auto-Hide")]
    [SerializeField] private bool autoHide = true;
    [SerializeField] private float displayDuration = 5f;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;
        if (!other.CompareTag(playerTag)) return;

        hasTriggered = true;
        TextHints.message = messageText;
        TextHints.textOn = true;

        if (autoHide)
        {
            StartCoroutine(HideMessageAfterDelay(displayDuration));
        }
    }

    private IEnumerator HideMessageAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        TextHints.textOn = false;
    }
}
