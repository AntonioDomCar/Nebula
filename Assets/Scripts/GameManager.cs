using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Nivel")]
    [SerializeField] private int levelNumber = 1;
    [SerializeField] private string nextLevelScene = "Level 2";   // vacío si es el último nivel
    [SerializeField] private string mainMenuScene = "MainMenu";

    [Header("UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject nextLevelButton;
    [SerializeField] private float panelDelay = 1.2f;   // tiempo para ver la explosión antes del panel

    public bool IsOver { get; private set; }

    private int score;
    private PlayerShooting shooting;
    private PlayerMovement movement;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;

        shooting = FindAnyObjectByType<PlayerShooting>();
        movement = FindAnyObjectByType<PlayerMovement>();

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (victoryPanel != null) victoryPanel.SetActive(false);

        UpdateScore();
    }

    void Update()
    {
        // Atajo opcional: R reinicia cuando la partida ha terminado
        if (IsOver && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            Restart();
    }

    public void AddScore(int points)
    {
        score += points;
        UpdateScore();
    }

    public void GameOver() { EndGame(false); }
    public void Win()      { EndGame(true); }

    private void EndGame(bool victory)
    {

        Debug.Log("EndGame → victoria: " + victory);
        
        if (IsOver) return;
        IsOver = true;

        SetPlayerControl(false);

        // Se guarda al momento, por si el jugador cierra el juego antes de ver el panel
        if (victory) LevelProgress.CompleteLevel(levelNumber);

        StartCoroutine(ShowPanel(victory));
    }

    private IEnumerator ShowPanel(bool victory)
    {
        yield return new WaitForSecondsRealtime(panelDelay);

        if (victory)
        {
            if (victoryPanel != null) victoryPanel.SetActive(true);
            if (nextLevelButton != null) nextLevelButton.SetActive(HasNextLevel());
        }
        else
        {
            if (gameOverPanel != null) gameOverPanel.SetActive(true);
        }
    }

    private bool HasNextLevel()
    {
        // Solo si hay escena siguiente y está añadida a la build
        return !string.IsNullOrEmpty(nextLevelScene) && Application.CanStreamedLevelBeLoaded(nextLevelScene);
    }

    public void SetPlayerControl(bool enabled)
    {
        if (shooting != null) shooting.enabled = enabled;
        if (movement != null) movement.enabled = enabled;
    }

    // ---- Botones ----
    public void Restart()       { Load(SceneManager.GetActiveScene().name); }
    public void GoToMainMenu()  { Load(mainMenuScene); }
    public void NextLevel()     { if (HasNextLevel()) Load(nextLevelScene); }

    private void Load(string sceneName)
    {
        DOTween.KillAll();
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(sceneName);
    }

    private void UpdateScore()
    {
        if (scoreText != null) scoreText.text = "Puntos: " + score;
    }
}