using UnityEngine;
using UnityEngine.UI;

public class TextHints : MonoBehaviour
{
    public static string message;
    public static bool textOn;

    [SerializeField] private float textOnTime = 5.0f;

    private Text textHint;
    private float timer = 0.0f;
    private string lastMessage = "";

    private void Awake()
    {
        textHint = GetComponent<Text>();
        if (textHint != null)
        {
            textHint.text = "";
            textHint.enabled = false;
        }
        textOn = false;
    }

    private void Update()
    {
        if (textHint == null) return;

        if (textOn)
        {
            // Restart the timer if a new hint message comes in
            if (message != lastMessage)
            {
                lastMessage = message;
                timer = 0.0f;
            }

            textHint.enabled = true;
            textHint.text = message ?? "";
            timer += Time.deltaTime;

            if (timer >= textOnTime)
            {
                textOn = false;
                textHint.enabled = false;
                timer = 0.0f;
                lastMessage = "";
            }
        }
    }
}