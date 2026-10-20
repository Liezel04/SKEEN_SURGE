using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    [Header("Menu Interface Reference Links")]
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private GameObject instructionsPanel;
    [SerializeField] private TMP_Text leaderboardText;

    private void Start()
    {
        // Unlocks mouse cursor for menu navigation
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (instructionsPanel != null)
        {
            instructionsPanel.SetActive(false);
        }

        // Clears input text to force the placeholder visible
        if (nameInputField != null)
        {
            nameInputField.text = "";
        }

        UpdateLeaderboardDisplay();
    }

    public void ClickPlayGame()
    {
        string finalName = "Champion";

        if (nameInputField != null && !string.IsNullOrEmpty(nameInputField.text))
        {
            finalName = nameInputField.text;
        }

        // Saves active player name to local storage
        PlayerPrefs.SetString("ActivePlayerName", finalName);
        PlayerPrefs.Save();

        Debug.Log("MainMenuManager: Loading active gameplay arena scene for " + finalName);
        SceneManager.LoadScene("SkeenSurge_Arena");
    }

    public void OpenInstructions()
    {
        // Toggles instructions panel visibility
        if (instructionsPanel != null)
        {
            bool currentPanelState = instructionsPanel.activeSelf;
            instructionsPanel.SetActive(!currentPanelState);
            Debug.Log("MainMenuManager: Instructions panel display state toggled to " + !currentPanelState);
        }
    }

    public void CloseInstructions()
    {
        if (instructionsPanel != null)
        {
            instructionsPanel.SetActive(false);
        }
    }

    public void ClickQuitGame()
    {
        Debug.Log("MainMenuManager: Processing application exit request.");

        // Halts application or editor playback loop
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void UpdateLeaderboardDisplay()
    {
        if (leaderboardText == null) return;

        // Fetches saved high score records
        string topPlayer1 = PlayerPrefs.GetString("Leader1_Name", "Empty");
        int seconds1 = PlayerPrefs.GetInt("Leader1_Time", 0);

        string topPlayer2 = PlayerPrefs.GetString("Leader2_Name", "Empty");
        int seconds2 = PlayerPrefs.GetInt("Leader2_Time", 0);

        string topPlayer3 = PlayerPrefs.GetString("Leader3_Name", "Empty");
        int seconds3 = PlayerPrefs.GetInt("Leader3_Time", 0);

        // Formats raw seconds into MM:SS structures
        string time1 = string.Format("{0:00}:{1:00}", seconds1 / 60, seconds1 % 60);
        string time2 = string.Format("{0:00}:{1:00}", seconds2 / 60, seconds2 % 60);
        string time3 = string.Format("{0:00}:{1:00}", seconds3 / 60, seconds3 % 60);

        // Draws ranked scores onto UI text layout canvas
        leaderboardText.text = $"1. {topPlayer1} - {time1}\n\n" +
                               $"2. {topPlayer2} - {time2}\n\n" +
                               $"3. {topPlayer3} - {time3}";
    }
}










