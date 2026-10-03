using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

// Attach to an empty "MenuManager" object in the MainMenu scene.
public class MainMenuScript : MonoBehaviour
{
    public GameObject levelPanel;      // panel holding the Easy / Hard buttons
    public TMP_Text selectedLevelText;    //  label like "Level: Easy"
    public string gameSceneName = "GameScene";

    void Start()
    {
        levelPanel.SetActive(false);
        UpdateLabel();
    }

    // "Select Level" button
    public void OpenLevelSelect()
    {
        levelPanel.SetActive(true);
    }

    // "Easy" button inside the panel
    public void SelectEasy()
    {
        GameSettings.SetEasy();
        levelPanel.SetActive(false);
        UpdateLabel();
    }

    // "Hard" button inside the panel
    public void SelectHard()
    {
        GameSettings.SetHard();
        levelPanel.SetActive(false);
        UpdateLabel();
    }

    // "Play" button
    public void Play()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    void UpdateLabel()
    {
        if (selectedLevelText != null)
            selectedLevelText.text = "Level: " + GameSettings.levelName;
    }
}
