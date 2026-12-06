using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public bool tookShower = false;
    public bool cameThroughForest = false;
    public bool cameThroughMirror = false;
    public bool isNaked = false;
    public int hunger = 100;
    public int foodInBag = 0;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SaveGame(string nextSceneName)
    {
        if (nextSceneName == "MainMenu")
        {
            ClearSave();
            return;
        }

        PlayerPrefs.SetInt("Shower", tookShower ? 1 : 0);
        PlayerPrefs.SetInt("Forest", cameThroughForest ? 1 : 0);
        PlayerPrefs.SetInt("Mirror", cameThroughMirror ? 1 : 0);
        PlayerPrefs.SetInt("Naked", isNaked ? 1 : 0);
        PlayerPrefs.SetInt("Hunger", hunger);
        PlayerPrefs.SetInt("Food", foodInBag);
        PlayerPrefs.SetString("SavedScene", nextSceneName);
        PlayerPrefs.Save();
        Debug.Log("Game saved. Next scene: " + nextSceneName);
    }

    public void LoadGame()
    {
        tookShower = PlayerPrefs.GetInt("Shower", 0) == 1;
        cameThroughForest = PlayerPrefs.GetInt("Forest", 0) == 1;
        cameThroughMirror = PlayerPrefs.GetInt("Mirror", 0) == 1;
        isNaked = PlayerPrefs.GetInt("Naked", 0) == 1;
        hunger = PlayerPrefs.GetInt("Hunger", 100);
        foodInBag = PlayerPrefs.GetInt("Food", 0);
    }

    public void ClearSave()
    {
        PlayerPrefs.DeleteKey("Shower");
        PlayerPrefs.DeleteKey("Forest");
        PlayerPrefs.DeleteKey("Mirror");
        PlayerPrefs.DeleteKey("Naked");
        PlayerPrefs.DeleteKey("Hunger");
        PlayerPrefs.DeleteKey("Food");
        PlayerPrefs.DeleteKey("SavedScene");
        tookShower = false;
        cameThroughForest = false;
        cameThroughMirror = false;
        isNaked = false;
        hunger = 100;
        foodInBag = 0;
    }
}