using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text messageText;

    public bool IsOver { get; private set; }
    private int score;

    void Awake()
    {
        Instance = this;
        if (messageText != null) messageText.text = "";
        UpdateScore();
    }

    void Update()
    {
        if (IsOver && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void AddScore(int points)
    {
        score += points;
        UpdateScore();
    }

    public void GameOver() { EndGame("GAME OVER"); }
    public void Win()      { EndGame("¡HAS GANADO!"); }

    private void EndGame(string message)
    {
        if (IsOver) return;
        IsOver = true;

        if (messageText != null) messageText.text = message + "\nPulsa R para reiniciar";

        PlayerShooting shooting = FindFirstObjectByType<PlayerShooting>();
        if (shooting != null) shooting.enabled = false;
        PlayerMovement movement = FindFirstObjectByType<PlayerMovement>();
        if (movement != null) movement.enabled = false;
    }

    private void UpdateScore()
    {
        if (scoreText != null) scoreText.text = "Puntos: " + score;
    }
}