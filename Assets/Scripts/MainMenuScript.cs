using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// Attach to "MenuManager" in the MainMenu scene.
public class MainMenuScript : MonoBehaviour
{
    public GameObject levelPanel;
    public TMP_Text selectedLevelText;
    public string gameSceneName = "GameScene";

    void Start()
    {
        levelPanel.SetActive(false);
        UpdateLabel();
    }

    public void OpenLevelSelect() { levelPanel.SetActive(true); }

    public void SelectEasy()
    {
        GameSettings.SetEasy();
        levelPanel.SetActive(false);
        UpdateLabel();
    }

    public void SelectHard()
    {
        GameSettings.SetHard();
        levelPanel.SetActive(false);
        UpdateLabel();
    }

    public void Play() { SceneManager.LoadScene(gameSceneName); }

    void UpdateLabel()
    {
        if (selectedLevelText != null)
            selectedLevelText.text = "Level: " + GameSettings.levelName;
    }
}
