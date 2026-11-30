using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PressAnyKey : MonoBehaviour
{
    [SerializeField] private string nextScene = "MainMenu";
    [SerializeField] private CanvasGroup promptGroup;   // el texto "Pulsa cualquier botón"
    [SerializeField] private float blinkDuration = 0.8f;

    private bool loading;

    void Start()
    {
        // Parpadeo suave del texto
        promptGroup.alpha = 1f;
        promptGroup.DOFade(0.2f, blinkDuration)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine)
            .SetLink(gameObject);
    }

    void Update()
    {
        if (loading) return;

        bool pressed =
            (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) ||
            (Mouse.current != null && (Mouse.current.leftButton.wasPressedThisFrame ||
                                       Mouse.current.rightButton.wasPressedThisFrame)) ||
            (Gamepad.current != null && (Gamepad.current.buttonSouth.wasPressedThisFrame ||
                                         Gamepad.current.startButton.wasPressedThisFrame));

        if (pressed)
        {
            loading = true;
            SceneManager.LoadScene(nextScene);
        }
    }
}