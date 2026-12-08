using UnityEngine;
using TMPro; // Required for TextMeshPro

public class TestFps: MonoBehaviour
{
    public TextMeshProUGUI fpsText;

    private float timer;
    private int frameCount;

    void Update()
    {
        // Track time and frames using unscaledDeltaTime so it works even if the game is paused
        timer += Time.unscaledDeltaTime;
        frameCount++;

        // Update the text every 0.5 seconds so it's readable and doesn't flicker
        if (timer >= 0.5f)
        {
            int fps = Mathf.RoundToInt(frameCount / timer);
            fpsText.text = fps + " FPS";

            // Reset counters
            timer = 0f;
            frameCount = 0;
        }
    }
}