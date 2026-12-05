using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string levelSelectScene = "LevelSelect";
    [SerializeField] private string shipSelectScene = "CharacterSelect";

    // Botón JUGAR → selección de niveles
    public void Play()
    {
        SceneManager.LoadScene(levelSelectScene);
    }

    // Botón NAVE → selección de nave
    public void OpenShipSelect()
    {
        SceneManager.LoadScene(shipSelectScene);
    }

    // Botón SALIR
    public void Quit()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}