using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Правила игры")]
    public int starsToWin = 20;
    public int maxHits = 10; // Общие жизни (и для туч, и для заклинаний)

    [Header("UI Элементы")]
    public GameObject menuPanel;
    public GameObject resultPanel;
    public GameObject restartButton;
    public TextMeshProUGUI resultText;
    public TextMeshProUGUI scoreText;

    [Header("Мобильное управление")]
    public GameObject joystick;

    private int currentStars = 0;
    private int trapHits = 0; // Оставили старое имя переменной, чтобы не переделывать весь UI

    public bool isGameOver = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (menuPanel != null) menuPanel.SetActive(true);
        if (resultPanel != null) resultPanel.SetActive(false);
        if (restartButton != null) restartButton.SetActive(false);
        if (scoreText != null) scoreText.gameObject.SetActive(false);
        if (joystick != null) joystick.SetActive(false);

        Time.timeScale = 0f;
        UpdateScoreUI();
    }

    public void StartGame()
    {
        if (menuPanel != null) menuPanel.SetActive(false);
        if (scoreText != null) scoreText.gameObject.SetActive(true);
        if (joystick != null) joystick.SetActive(true);
        Time.timeScale = 1f;
    }

    public void AddStar()
    {
        if (isGameOver) return;
        currentStars++;
        UpdateScoreUI();
        if (currentStars >= starsToWin) WinGame();
    }

    // ЭТОТ МЕТОД ТЕПЕРЬ ВЫЗЫВАЕТСЯ И ДЛЯ ТУЧ, И ДЛЯ ЗАКЛИНАНИЙ
    public void TakeDamage()
    {
        if (isGameOver) return;
        trapHits++;
        UpdateScoreUI();
        if (trapHits >= maxHits) LoseGame("Ты потеряла все жизни!");
    }

    public void CaughtByWitch()
    {
        if (isGameOver) return;
        LoseGame("Ведьма тебя поймала!");
    }

    private void WinGame()
    {
        isGameOver = true;
        if (resultPanel != null) resultPanel.SetActive(true);
        if (restartButton != null) restartButton.SetActive(true);
        if (joystick != null) joystick.SetActive(false);
        if (resultText != null) resultText.text = "ПОБЕДА!\nТы собрала все звезды!";
    }

    private void LoseGame(string reason)
    {
        isGameOver = true;
        if (resultPanel != null) resultPanel.SetActive(true);
        if (restartButton != null) restartButton.SetActive(true);
        if (joystick != null) joystick.SetActive(false);
        if (resultText != null) resultText.text = $"ПОРАЖЕНИЕ!\n{reason}";
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            // Теперь показываем жизни, а не просто тучи
            scoreText.text = $"Звезды: {currentStars} / {starsToWin}\nЖизни: {maxHits - trapHits} / {maxHits}";
        }
    }
}