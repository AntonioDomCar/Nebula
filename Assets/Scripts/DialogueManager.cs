using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private Image portraitImage;
    [SerializeField] private GameObject continueArrow;   // opcional: icono parpadeante

    [Header("Settings")]
    [SerializeField] private float charsPerSecond = 40f;
    [SerializeField] private DialogueLine[] lines;

    [Header("Events")]
    [SerializeField] private UnityEvent onDialogueStart;
    [SerializeField] private UnityEvent onDialogueEnd;

    private int index;
    private bool typing;
    private bool active;
    private Coroutine typingRoutine;
    public bool IsActive => active;

    void Start()
    {
        panel.SetActive(false);
        StartDialogue();
    }

    public void StartDialogue()
    {
        if (lines.Length == 0) { onDialogueEnd.Invoke(); return; }

        active = true;
        index = 0;
        panel.SetActive(true);
        onDialogueStart.Invoke();
        ShowLine();
    }

    void Update()
    {
        if (!active) return;

        bool pressed =
            (Keyboard.current != null && (Keyboard.current.spaceKey.wasPressedThisFrame ||
                                          Keyboard.current.enterKey.wasPressedThisFrame)) ||
            (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) ||
            (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame);

        if (!pressed) return;

        if (typing) CompleteLine();   // primer pulso: muestra todo el texto
        else NextLine();              // segundo pulso: pasa a la siguiente
    }

    private void ShowLine()
    {
        DialogueLine line = lines[index];

        nameText.text = line.speakerName;
        portraitImage.sprite = line.portrait;
        portraitImage.enabled = line.portrait != null;
        if (continueArrow != null) continueArrow.SetActive(false);

        if (typingRoutine != null) StopCoroutine(typingRoutine);
        typingRoutine = StartCoroutine(TypeLine(line.text));
    }

    private IEnumerator TypeLine(string text)
    {
        typing = true;
        bodyText.text = text;
        bodyText.maxVisibleCharacters = 0;

        int total = text.Length;
        float visible = 0f;
        while (visible < total)
        {
            visible += charsPerSecond * Time.unscaledDeltaTime;
            bodyText.maxVisibleCharacters = Mathf.FloorToInt(visible);
            yield return null;
        }

        CompleteLine();
    }

    private void CompleteLine()
    {
        if (typingRoutine != null) StopCoroutine(typingRoutine);
        bodyText.maxVisibleCharacters = int.MaxValue;
        typing = false;
        if (continueArrow != null) continueArrow.SetActive(true);
    }

    private void NextLine()
    {
        index++;
        if (index >= lines.Length) EndDialogue();
        else ShowLine();
    }

    private void EndDialogue()
    {
        active = false;
        panel.SetActive(false);
        onDialogueEnd.Invoke();
    }
}