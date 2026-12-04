using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

// Attach to "LogicManager" in GameScene.
public class LogicScript : MonoBehaviour
{
    [Header("Score")]
    public TMP_Text pipesText;
    public TMP_Text coinsText;
    [HideInInspector] public int pipesPassed = 0;
    [HideInInspector] public int coinsCollected = 0;

    [Header("Timer (game ends when it reaches 0)")]
    public float gameDuration = 60f;
    public TMP_Text timerText;
    private float timeLeft;

    [Header("Power")]
    public Image powerFill;                 // Image Type = Filled, Horizontal
    public TMP_Text powerText;
    public int powerLossPerHit = 5;
    public Color fullPowerColor = new Color(0.55f, 0.80f, 0.40f);
    public Color lowPowerColor = new Color(0.90f, 0.30f, 0.33f);
    [HideInInspector] public int power = 100;

    [Header("Rewards")]
    public int coinsForShield = 10;
    public float shieldDuration = 5f;
    public int pipesForMagnet = 10;
    public float magnetDuration = 10f;
    public TMP_Text rewardText;             // shows "Shield 4s" / "Magnet 9s"
    [HideInInspector] public bool shieldActive = false;
    [HideInInspector] public bool magnetActive = false;
    private float shieldTimer, magnetTimer;
    private int nextShieldAt, nextMagnetAt;

    [Header("Screens")]
    public GameObject gameOverScreen;       // power reached 0
    public TMP_Text gameOverStatsText;
    public GameObject winScreen;            // time is up
    public TMP_Text winStatsText;

    [Header("Audio")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioClip collisionClip;
    public AudioClip gameOverClip;
    public AudioClip winClip;
    public AudioClip coinClip;
    public AudioClip shieldClip;
    public AudioClip magnetClip;
    public AudioClip shieldBlockClip;

    [HideInInspector] public bool isGameActive = true;

    void Start()
    {
        gameOverScreen.SetActive(false);
        winScreen.SetActive(false);

        timeLeft = gameDuration;
        nextShieldAt = coinsForShield;
        nextMagnetAt = pipesForMagnet;

        UpdateScoreUI();
        UpdatePowerUI();
        UpdateTimerUI();
        UpdateRewardUI();
    }

    void Update()
    {
        if (!isGameActive) return;

        // Timer
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0)
        {
            timeLeft = 0;
            UpdateTimerUI();
            TimeUp();
            return;
        }
        UpdateTimerUI();

        // Rewards count down
        if (shieldActive)
        {
            shieldTimer -= Time.deltaTime;
            if (shieldTimer <= 0) shieldActive = false;
        }
        if (magnetActive)
        {
            magnetTimer -= Time.deltaTime;
            if (magnetTimer <= 0) magnetActive = false;
        }
        UpdateRewardUI();
    }

    // ---------- Score ----------
    public void AddPipe()
    {
        if (!isGameActive) return;
        pipesPassed++;
        UpdateScoreUI();

        if (pipesPassed >= nextMagnetAt)
        {
            ActivateMagnet();
            nextMagnetAt += pipesForMagnet;     // next magnet after 10 more pans
        }
    }

    public void AddCoin(int amount)
    {
        if (!isGameActive) return;
        coinsCollected += amount;
        UpdateScoreUI();
        Play(coinClip);

        if (coinsCollected >= nextShieldAt)
        {
            ActivateShield();
            nextShieldAt += coinsForShield;     // next shield after 10 more coins
        }
    }

    // ---------- Rewards ----------
    void ActivateShield()
    {
        shieldActive = true;
        shieldTimer = shieldDuration;
        Play(shieldClip);
    }

    void ActivateMagnet()
    {
        magnetActive = true;
        magnetTimer = magnetDuration;
        Play(magnetClip);
    }

    public void ShieldBlocked()
    {
        Play(shieldBlockClip);
    }

    // ---------- Power ----------
    public void HitObstacle()
    {
        if (!isGameActive) return;

        power = Mathf.Max(0, power - powerLossPerHit);
        UpdatePowerUI();

        if (power <= 0)
        {
            isGameActive = false;
            StartCoroutine(GameOverSequence());
        }
        else
        {
            Play(collisionClip);
        }
    }

    // Collision sound first, THEN game over sound
    IEnumerator GameOverSequence()
    {
        if (collisionClip != null)
        {
            sfxSource.PlayOneShot(collisionClip);
            yield return new WaitForSeconds(collisionClip.length);
        }
        musicSource.volume *= 0.3f;
        Play(gameOverClip);
        gameOverStatsText.text = StatsText();
        gameOverScreen.SetActive(true);
    }

    void TimeUp()
    {
        isGameActive = false;
        musicSource.volume *= 0.3f;
        Play(winClip);
        winStatsText.text = StatsText();
        winScreen.SetActive(true);
    }

    // ---------- UI ----------
    string StatsText()
    {
        return "Pans passed: " + pipesPassed + "\nButter collected: " + coinsCollected;
    }

    void UpdateScoreUI()
    {
        pipesText.text = pipesPassed.ToString();
        coinsText.text = coinsCollected.ToString();
    }

    void UpdatePowerUI()
    {
        float p = power / 100f;
        powerFill.fillAmount = p;
        powerFill.color = Color.Lerp(lowPowerColor, fullPowerColor, p);
        if (powerText != null) powerText.text = power + "%";
    }

    void UpdateTimerUI()
    {
        timerText.text = Mathf.CeilToInt(timeLeft).ToString();
    }

    void UpdateRewardUI()
    {
        if (rewardText == null) return;
        string s = "";
        if (shieldActive) s += "Shield " + Mathf.CeilToInt(shieldTimer) + "s   ";
        if (magnetActive) s += "Magnet " + Mathf.CeilToInt(magnetTimer) + "s";
        rewardText.text = s;
    }

    void Play(AudioClip clip)
    {
        if (clip != null) sfxSource.PlayOneShot(clip);
    }

    // ---------- Buttons ----------
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
