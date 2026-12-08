using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    [Header("Ammo")]
    [SerializeField] private TMP_Text ammoText;
    [SerializeField] private int lowAmmoThreshold = 5;
    [SerializeField] private Color lowAmmoColor = Color.red;

    [Header("Lives")]
    [SerializeField] private Transform heartsContainer;
    [SerializeField] private Image heartPrefab;
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;   // opcional: si está vacío, se oscurece el corazón

    private PlayerShooting shooting;
    private PlayerHealth health;
    private Color ammoNormalColor;
    private readonly List<Image> hearts = new List<Image>();

    void Start()
    {
        shooting = FindAnyObjectByType<PlayerShooting>();
        health = FindAnyObjectByType<PlayerHealth>();

        if (ammoText != null) ammoNormalColor = ammoText.color;

        if (shooting != null)
        {
            shooting.OnAmmoChanged += UpdateAmmo;
            UpdateAmmo(shooting.CurrentAmmo, shooting.MaxAmmo);
        }

        if (health != null)
        {
            BuildHearts(health.MaxLives);
            health.OnLivesChanged += UpdateHearts;
            UpdateHearts(health.Lives, health.MaxLives);
        }
    }

    void OnDestroy()
    {
        if (shooting != null) shooting.OnAmmoChanged -= UpdateAmmo;
        if (health != null) health.OnLivesChanged -= UpdateHearts;
    }

    private void UpdateAmmo(int current, int max)
    {
        if (ammoText == null) return;

        ammoText.text = "x" + current;
        ammoText.color = current <= lowAmmoThreshold ? lowAmmoColor : ammoNormalColor;
    }

    private void BuildHearts(int max)
    {
        foreach (Image h in hearts) Destroy(h.gameObject);
        hearts.Clear();

        for (int i = 0; i < max; i++)
        {
            Image heart = Instantiate(heartPrefab, heartsContainer);
            heart.sprite = fullHeart;
            hearts.Add(heart);
        }
    }

    private void UpdateHearts(int current, int max)
    {
        for (int i = 0; i < hearts.Count; i++)
        {
            bool full = i < current;

            if (emptyHeart != null)
            {
                hearts[i].sprite = full ? fullHeart : emptyHeart;
                hearts[i].color = Color.white;
            }
            else
            {
                hearts[i].sprite = fullHeart;
                hearts[i].color = full ? Color.white : new Color(0.2f, 0.2f, 0.2f, 0.6f);
            }
        }
    }
}