using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private string mainMenuScene = "MainMenu";

    private bool paused;
    private PlayerMovement movement;
    private PlayerShooting shooting;
    private DialogueManager dialogue;
    private bool movementWasOn;
    private bool shootingWasOn;

    void Start()
    {
        Time.timeScale = 1f;            // por si venimos de otra escena pausada
        AudioListener.pause = false;
        pausePanel.SetActive(false);

        movement = FindAnyObjectByType<PlayerMovement>();
        shooting = FindAnyObjectByType<PlayerShooting>();
        dialogue = FindAnyObjectByType<DialogueManager>();
    }

    void Update()
    {
        bool pressed =
            (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) ||
            (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame);

        if (!pressed) return;

        if (paused) Resume();
        else Pause();
    }

    public void Pause()
    {
        if (paused) return;
        if (GameManager.Instance != null && GameManager.Instance.IsOver) return;   // no se pausa en GAME OVER
        if (dialogue != null && dialogue.IsActive) return;                         // ni durante el tutorial

        paused = true;

        // Bloquea al jugador y recuerda cómo estaba
        movementWasOn = movement != null && movement.enabled;
        shootingWasOn = shooting != null && shooting.enabled;
        if (movement != null) movement.enabled = false;
        if (shooting != null) shooting.enabled = false;

        Time.timeScale = 0f;
        AudioListener.pause = true;
        pausePanel.SetActive(true);
    }

    public void Resume()
    {
        if (!paused) return;
        paused = false;

        Time.timeScale = 1f;
        AudioListener.pause = false;
        pausePanel.SetActive(false);

        if (movement != null && movementWasOn) movement.enabled = true;
        if (shooting != null && shootingWasOn) shooting.enabled = true;
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;            // imprescindible antes de cambiar de escena
        AudioListener.pause = false;
        SceneManager.LoadScene(mainMenuScene);
    }
}