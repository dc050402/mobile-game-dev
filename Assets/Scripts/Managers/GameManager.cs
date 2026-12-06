
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject gameOverPanel;
    public GameObject pausePanel;
    public GameObject zenModeButton;
    public TMP_Text scoreText;
    public TMP_Text energyText;
    public TMP_Text highScoreText;
    private int highScore;

    private float score;
    private bool isGameOver;
    private bool isPaused = false;

    public int zenEnergy = 0;
    public int maxZenEnergy = 100;
    public float barSmoothSpeed = 3f;
    private float targetBarFill = 0f;

    public Image zenBarFill;
    public ZenRippleEffect zenRipple;

    public float zenModeDuration = 5f;
    public float slowMotionScale = 0.5f;

    public float currentGameSpeed = 5f;
    public float difficulty = 1f;
    public float difficultyIncrease = 0.0001f;
    public float maxDifficulty = 1.5f;

    private bool isZenModeActive = false;

    public void AddScore(int amount)
    {
        if (isGameOver) return;

        score += amount;
        UpdateScore();
    }

    public void AddZenEnergy(int amount)
    {
        if (isGameOver) return;

        zenEnergy = Mathf.Clamp(
            zenEnergy + amount, 0, maxZenEnergy
        );

        UpdateEnergy();
    }

    private System.Collections.IEnumerator ZenModeCoroutine()
    {
        isZenModeActive = true;
        Time.timeScale = slowMotionScale;

        if (AudioManager.Instance != null)
            AudioManager.Instance.SetSlowMotionMusic(true);

        float remainingTime = zenModeDuration;
        zenBarFill.fillAmount = 1f;

        while (remainingTime > 0)
        {
            if (!isPaused)
            {
                remainingTime -= Time.unscaledDeltaTime;

                zenBarFill.fillAmount = Mathf.Clamp01(
                    remainingTime / zenModeDuration
                );
            }

            yield return null;
        }

        zenBarFill.fillAmount = 0f;

        if (!isPaused)
            Time.timeScale = 1f;

        if (AudioManager.Instance != null)
            AudioManager.Instance.SetSlowMotionMusic(false);

        isZenModeActive = false;
        UpdateEnergy();
        UpdateZenButtonVisibility();
    }

    void UpdateZenButtonVisibility()
    {
        if (zenModeButton != null)
        {
            zenModeButton.SetActive(
                !isGameOver &&
                !isPaused &&
                zenEnergy >= maxZenEnergy &&
                !isZenModeActive
            );
        }
    }

    public void ActivateZenMode()
    {
        if (isGameOver || isPaused) return;
        if (zenEnergy < maxZenEnergy) return;
        if (isZenModeActive) return;

        zenEnergy = 0;
        UpdateEnergy();

        if (zenRipple != null)
        zenRipple.PlayRipple();

        StartCoroutine(ZenModeCoroutine());
    }

    void Start()
    {
        Time.timeScale = 1f;
        score = 0f;
        zenEnergy = 0;
        isGameOver = false;
        isPaused = false;

        UpdateZenButtonVisibility();
        UpdateScore();
        UpdateEnergy();
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        UpdateHighScore();
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
                ReturnToMainMenu();
            else
                PauseGame();
        }

        if (isGameOver || isPaused) return;

        difficulty += difficultyIncrease * Time.deltaTime;
        difficulty = Mathf.Min(difficulty, maxDifficulty);
        currentGameSpeed = Mathf.Lerp(
            5f,
            7f,
            Mathf.InverseLerp(1f, maxDifficulty, difficulty)
        );

        if (zenBarFill != null && !isZenModeActive)
        {
            zenBarFill.fillAmount = Mathf.Lerp(
                zenBarFill.fillAmount,
                targetBarFill,
                barSmoothSpeed * Time.unscaledDeltaTime
            );
        }

        score += Time.deltaTime;
        UpdateScore();
    }

    void UpdateScore()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " +
                Mathf.FloorToInt(score);
        }
    }

    void UpdateHighScore()
    {
        if (highScoreText != null)
        {
            highScoreText.text = "Best: " + highScore;
        }
    }

    void UpdateEnergy()
    {
        targetBarFill = (float)zenEnergy / maxZenEnergy;

        if (energyText != null)
        {
            energyText.text = "Zen Energy: " +
                zenEnergy + " / " + maxZenEnergy;
        }

        if (zenModeButton != null)
        {
            zenModeButton.SetActive(zenEnergy >= maxZenEnergy);
        }
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        UpdateZenButtonVisibility();

        if (AudioManager.Instance != null)
        AudioManager.Instance.SetSlowMotionMusic(false);

        int finalScore = Mathf.FloorToInt(score);

        if (finalScore > highScore)
        {
            highScore = finalScore;

            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();

            UpdateHighScore();
        }

        if (zenModeButton != null)
        {
            zenModeButton.SetActive(false);
        }

        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        if (AudioManager.Instance != null)
            AudioManager.Instance.SetSlowMotionMusic(false);

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void PauseGame()
    {
        if (isGameOver) return;

        isPaused = true;
        UpdateZenButtonVisibility();
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isPaused = false;
        UpdateZenButtonVisibility();
        pausePanel.SetActive(false);

        Time.timeScale = isZenModeActive
            ? slowMotionScale
            : 1f;

        if (AudioManager.Instance != null)
            AudioManager.Instance.SetSlowMotionMusic(isZenModeActive);
    }

    public void TogglePause()
    {
        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitToPhone()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }
}
