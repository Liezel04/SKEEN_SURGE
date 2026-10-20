using UnityEngine;

public class HighScoreManager : MonoBehaviour
{
    // Saves every round played to the local leaderboard, shifting older entries down
    public static void RecordMatchPerformance(float totalSecondsSurvived)
    {
        // Synced key reference cleanly to match the MainMenuManager data hook exactly
        string activePlayer = PlayerPrefs.GetString("ActivePlayerName", "Player");
        int finalSeconds = Mathf.FloorToInt(totalSecondsSurvived);

        // Fetches current historical entry sheets out of local storage registry
        string p1Name = PlayerPrefs.GetString("Leader1_Name", "Empty");
        int p1Time = PlayerPrefs.GetInt("Leader1_Time", 0);

        string p2Name = PlayerPrefs.GetString("Leader2_Name", "Empty");
        int p2Time = PlayerPrefs.GetInt("Leader2_Time", 0);

        // Cascades history down line by line to keep every score visible
        PlayerPrefs.SetInt("Leader3_Time", p2Time);
        PlayerPrefs.SetString("Leader3_Name", p2Name);

        PlayerPrefs.SetInt("Leader2_Time", p1Time);
        PlayerPrefs.SetString("Leader2_Name", p1Name);

        // Pushes the absolute latest match round directly into Slot 1
        PlayerPrefs.SetInt("Leader1_Time", finalSeconds);
        PlayerPrefs.SetString("Leader1_Name", activePlayer);

        PlayerPrefs.Save();
        Debug.Log("HighScoreManager: Leaderboard data updated in local data storage.");
    }
}


