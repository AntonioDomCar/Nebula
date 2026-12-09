using TMPro;
using UnityEngine;

public class PlayerHUD : MonoBehaviour
{
    [Header("Textos")]
    [SerializeField] private TMP_Text ammoText;
    [SerializeField] private TMP_Text livesText;

    [Header("Etiquetas")]
    [SerializeField] private string ammoLabel = "Munición";
    [SerializeField] private string livesLabel = "Vidas";
    [SerializeField] private bool showMaxAmmo = false;   // true = "Munición: 39/40"

    [Header("Avisos en rojo")]
    [SerializeField] private int lowAmmoThreshold = 5;
    [SerializeField] private int lowLivesThreshold = 1;
    [SerializeField] private Color lowColor = Color.red;

    private PlayerShooting shooting;
    private PlayerHealth health;
    private Color ammoNormalColor;
    private Color livesNormalColor;

    void Start()
    {
        shooting = FindAnyObjectByType<PlayerShooting>();
        health = FindAnyObjectByType<PlayerHealth>();

        if (ammoText != null) ammoNormalColor = ammoText.color;
        if (livesText != null) livesNormalColor = livesText.color;

        if (shooting != null)
        {
            shooting.OnAmmoChanged += UpdateAmmo;
            UpdateAmmo(shooting.CurrentAmmo, shooting.MaxAmmo);
        }

        if (health != null)
        {
            health.OnLivesChanged += UpdateLives;
            UpdateLives(health.Lives, health.MaxLives);
        }
    }

    void OnDestroy()
    {
        if (shooting != null) shooting.OnAmmoChanged -= UpdateAmmo;
        if (health != null) health.OnLivesChanged -= UpdateLives;
    }

    private void UpdateAmmo(int current, int max)
    {
        if (ammoText == null) return;

        ammoText.text = showMaxAmmo
            ? ammoLabel + ": " + current + "/" + max
            : ammoLabel + ": " + current;

        ammoText.color = current <= lowAmmoThreshold ? lowColor : ammoNormalColor;
    }

    private void UpdateLives(int current, int max)
    {
        if (livesText == null) return;

        livesText.text = livesLabel + ": " + current;
        livesText.color = current <= lowLivesThreshold ? lowColor : livesNormalColor;
    }
}