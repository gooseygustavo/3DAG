using UnityEngine;

public class HintSphereTrigger : MonoBehaviour
{
    [TextArea]
    [SerializeField] private string hintMessage = "Something I need is nearby. I should look around.";
    [SerializeField] private string finalMessage = "This should be everything I need. I can go back home now.";
    [SerializeField] private int maxPickupsRequired = 4;
    [SerializeField] private bool usePickupLimit = false;
    [SerializeField] private bool triggerOnce = true;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggerOnce && hasTriggered) return;
        if (!other.CompareTag("Player")) return;
        if (usePickupLimit && PickupCollect.pickupAmount >= maxPickupsRequired) return;
    
        TextHints.message = hintMessage;
        TextHints.textOn = true;
        hasTriggered = true;
    }
}