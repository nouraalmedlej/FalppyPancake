using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Attach to the "LogicManager" object in GameScene.
public class LogicScript : MonoBehaviour
{
    [Header("Score (butters collected)")]
    public int playerScore = 0;
    public int scoreToWin = 20;
    public Text scoreText;

    [Header("Screens")]
    public GameObject gameOverScreen;
    public GameObject winScreen;

    [Header("Audio")]
    public AudioSource musicSource;    // Loop ON, Play On Awake ON, background music
    public AudioSource sfxSource;      // Loop OFF, Play On Awake OFF
    public AudioClip collisionClip;
    public AudioClip gameOverClip;
    public AudioClip winClip;

    [HideInInspector] public bool isGameActive = true;

    void Start()
    {
        gameOverScreen.SetActive(false);
        winScreen.SetActive(false);
        UpdateScoreText();
    }

    public void AddScore(int amount)
    {
        if (!isGameActive) return;

        playerScore += amount;
        UpdateScoreText();

        if (playerScore >= scoreToWin)
            Win();
    }

    void UpdateScoreText()
    {
        scoreText.text = "Butter: " + playerScore + " / " + scoreToWin;
    }

    public void HitObstacle()
    {
        if (!isGameActive) return;
        isGameActive = false;
        StartCoroutine(GameOverSequence(true));
    }

    public void FellOffScreen()
    {
        if (!isGameActive) return;
        isGameActive = false;
        StartCoroutine(GameOverSequence(false));
    }

    // Collision sound first, THEN the game over sound (required by the assignment)
    IEnumerator GameOverSequence(bool playCollision)
    {
        if (playCollision && collisionClip != null)
        {
            sfxSource.PlayOneShot(collisionClip);
            yield return new WaitForSeconds(collisionClip.length);
        }

        musicSource.volume *= 0.3f;    // music keeps playing, just quieter
        if (gameOverClip != null) sfxSource.PlayOneShot(gameOverClip);
        gameOverScreen.SetActive(true);
    }

    void Win()
    {
        isGameActive = false;
        musicSource.volume *= 0.3f;
        if (winClip != null) sfxSource.PlayOneShot(winClip);
        winScreen.SetActive(true);
    }

    // Restart buttons
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Menu buttons
    public void GoToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
