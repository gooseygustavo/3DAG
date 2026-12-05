using UnityEngine;
using UnityEngine.UI;

public class PickupCollect : MonoBehaviour
{
    // Battery collection logic
    public static int pickupAmount = 0;

    // Holds the images
    public static RawImage hud;

    // Battery textures
    [SerializeField] private Texture pickup0Tex;
    [SerializeField] private Texture pickup1Tex;
    [SerializeField] private Texture pickup2Tex;
    [SerializeField] private Texture pickup3Tex;
    [SerializeField] private Texture pickup4Tex;

    // Object revealed at target pickup count
    [SerializeField] private GameObject objectToReveal;
    [SerializeField] private int pickupsToReveal = 4;

    void Start()
    {
        // Reset pickup counter at start of scene
        pickupAmount = 0;

        // Find the RawImage HUD component
        hud = GetComponentInChildren<RawImage>();

        // Hide the HUD image on Start
        if (hud != null)
        {
            hud.enabled = false;
            if (pickup0Tex != null)
            {
                hud.texture = pickup0Tex;
            }
        }

        // Hide the target object on Start
        if (objectToReveal != null)
        {
            objectToReveal.SetActive(false);
        }
    }

    private bool hasShownFourPickupHint = false;
    private float hintDisplayDuration = 5f;

    void Update()
    {
        if (hud != null)
        {
            if (pickupAmount == 1)
            {
                ApplyTexture(pickup1Tex, true);
            }
            else if (pickupAmount == 2)
            {
                ApplyTexture(pickup2Tex, true);
            }
            else if (pickupAmount == 3)
            {
                ApplyTexture(pickup3Tex, true);
            }
            else if (pickupAmount >= 4)
            {
                ApplyTexture(pickup4Tex, true);

                if (!hasShownFourPickupHint)
                {
                    hasShownFourPickupHint = true;
                    TextHints.message = "This should be everything I need. I can go back home now.";
                    TextHints.textOn = true;
                    StartCoroutine(HideHintAfterSeconds(hintDisplayDuration));
                }
            }
            else
            {
                ApplyTexture(pickup0Tex, hud.enabled);
            }
        }

        if (objectToReveal != null && pickupAmount >= pickupsToReveal && !objectToReveal.activeSelf)
        {
            objectToReveal.SetActive(true);
        }
    }

    private System.Collections.IEnumerator HideHintAfterSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        TextHints.textOn = false;
    }

    private void ApplyTexture(Texture targetTex, bool enableHud)
    {
        if (hud == null) return;

        if (targetTex != null)
        {
            hud.texture = targetTex;
        }

        hud.enabled = enableHud;
    }
}