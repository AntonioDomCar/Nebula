using System;
using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int lives = 3;
    [SerializeField] private float invulnerabilityTime = 1f;

    public event Action<int, int> OnLivesChanged;   // (vidas actuales, vidas máximas)
    public int Lives => lives;
    public int MaxLives => maxLives;

    private int maxLives;
    private bool isInvulnerable;
    private MeshRenderer[] renderers;

    void Awake()
    {
        renderers = GetComponentsInChildren<MeshRenderer>();
        maxLives = lives;
    }

    /// Devuelve true si el Player ha muerto
    public bool TakeDamage(int amount)
    {
        if (isInvulnerable) return false;

        lives = Mathf.Max(lives - amount, 0);
        Debug.Log("Vidas: " + lives);
        OnLivesChanged?.Invoke(lives, maxLives);

        if (lives <= 0) return true;

        StartCoroutine(InvulnerabilityRoutine());
        return false;
    }

    /// Devuelve true si se ha curado (false si ya tenía la vida al máximo)
    public bool Heal(int amount)
    {
        if (lives >= maxLives) return false;

        lives = Mathf.Min(lives + amount, maxLives);
        Debug.Log("Vidas: " + lives);
        OnLivesChanged?.Invoke(lives, maxLives);
        return true;
    }

    private IEnumerator InvulnerabilityRoutine()
    {
        isInvulnerable = true;

        float elapsed = 0f;
        while (elapsed < invulnerabilityTime)
        {
            foreach (var r in renderers) r.enabled = !r.enabled; // parpadeo
            yield return new WaitForSeconds(0.1f);
            elapsed += 0.1f;
        }

        foreach (var r in renderers) r.enabled = true;
        isInvulnerable = false;
    }
}