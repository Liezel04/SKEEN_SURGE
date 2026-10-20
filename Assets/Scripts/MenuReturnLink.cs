using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuReturnLink : MonoBehaviour
{
    // Called by the UI button click event to trigger the main menu scene load.
    public void LoadMainMenuScene()
    {
        Debug.Log("MenuReturnLink: Exiting arena level and returning to main menu.");

        SceneManager.LoadScene("MainMenu");
    }
}


