using UnityEngine;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Text survivalTimerText;

    private float matchElapsedTime = 0f;
    private bool isTracking = true;

    void Start()
    {
        matchElapsedTime = 0f;
    }

    void Update()
    {
        if (!isTracking) return;

        matchElapsedTime += Time.deltaTime;

        // Formats time into standard MM:SS string structure
        if (survivalTimerText != null)
        {
            int minutes = Mathf.FloorToInt(matchElapsedTime / 60f);
            int seconds = Mathf.FloorToInt(matchElapsedTime % 60f);
            survivalTimerText.text = string.Format("Survived: {0:00}:{1:00}", minutes, seconds);
        }
    }

    // Stops the timer countdown routine at player defeat
    public void StopTimer()
    {
        isTracking = false;
        Debug.Log("HUDManager: Match timing sequence stopped.");
    }
}





