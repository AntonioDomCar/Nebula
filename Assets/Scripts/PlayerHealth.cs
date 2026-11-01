using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int lives = 3;
    [SerializeField] private float invulnerabilityTime = 1f;

    private bool isInvulnerable;
    private MeshRenderer[] renderers;


    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    void Awake()
    {
        renderers = GetComponentsInChildren<MeshRenderer>();
    }

    /// <summary>
    /// Returns true if the player is dead, false otherwise.
    /// </summary>
    /// <param name="amount"></param>
    /// <returns></returns>
    public bool TakeDamage(int amount)
    {
        if (isInvulnerable) return false;

        lives -= amount;
        Debug.Log("Vidas: " + lives);

        if (lives <= 0) return true;

        StartCoroutine(InvulnerabilityRoutine());
        return false;
    }

    /// <summary>
    /// Coroutine that makes the player invulnerable for a certain amount of time, while also making the player blink to indicate invulnerability.
    /// </summary>
    /// <returns></returns>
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
