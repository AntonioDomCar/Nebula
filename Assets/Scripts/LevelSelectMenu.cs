using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelectMenu : MonoBehaviour
{
    [Serializable]
    public class LevelEntry
    {
        public int levelNumber = 1;
        public string sceneName = "Level 1";
        public Button button;
        public GameObject lockedIndicator;   // opcional: un texto o icono de "BLOQUEADO"
    }

    [SerializeField] private LevelEntry[] levels;
    [SerializeField] private string mainMenuScene = "MainMenu";

    void Start()
    {
        foreach (LevelEntry entry in levels)
        {
            bool unlocked = LevelProgress.IsUnlocked(entry.levelNumber);

            entry.button.interactable = unlocked;
            if (entry.lockedIndicator != null) entry.lockedIndicator.SetActive(!unlocked);

            LevelEntry e = entry;
            entry.button.onClick.RemoveAllListeners();
            entry.button.onClick.AddListener(() => LoadLevel(e));
        }
    }

    private void LoadLevel(LevelEntry entry)
    {
        if (!LevelProgress.IsUnlocked(entry.levelNumber)) return;
        SceneManager.LoadScene(entry.sceneName);
    }

    public void Back()
    {
        SceneManager.LoadScene(mainMenuScene);
    }

    // Para probar: clic derecho sobre el componente en el Inspector
    [ContextMenu("Resetear progreso")]
    private void ResetProgress()
    {
        LevelProgress.ResetProgress();
        Debug.Log("Progreso reseteado");
    }

    [ContextMenu("Desbloquear todo")]
    private void UnlockAll()
    {
        LevelProgress.UnlockAll(levels.Length);
        Debug.Log("Todos los niveles desbloqueados");
    }
}