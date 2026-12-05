using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainPanel;
    public GameObject settingsPanel;
    public GameObject creditsPanel;

    [Header("Scenes")]
    public string firstScene = "Home";

    [Header("Buttons")]
    public GameObject continueButton;

    void Start()
    {
        mainPanel.SetActive(true);
        settingsPanel.SetActive(false);
        creditsPanel.SetActive(false);

        if (PlayerPrefs.HasKey("SavedScene"))
        {
            continueButton.SetActive(true);
        }
        else
        {
            continueButton.SetActive(false);
        }
    }

    public void StartGame()
    {
        if (GameManager.instance != null) GameManager.instance.ClearSave();
        else PlayerPrefs.DeleteAll();

        SceneManager.LoadScene(firstScene);
    }

    public void ContinueGame()
    {
        if (GameManager.instance != null) GameManager.instance.LoadGame();

        string savedScene = PlayerPrefs.GetString("SavedScene");
        SceneManager.LoadScene(savedScene);
    }

    public void OpenSettings()
    {
        mainPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    public void OpenCredits()
    {
        mainPanel.SetActive(false);
        creditsPanel.SetActive(true);
    }

    public void CloseCredits()
    {
        creditsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    public void QuitGame()
    {
        Debug.Log("Game closed");
        Application.Quit();
    }
}