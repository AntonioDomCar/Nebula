using UnityEngine;

public class CollisionManager : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioClip collisionAudioClip;

    [Header("Particle System")]
    [SerializeField] private ParticleSystem collisionParticles;

    [Header("Muerte")]
    [SerializeField] private bool hideShipOnDeath = true;

    private AudioSource audioSource;
    private PlayerHealth playerHealth;
    private bool isControllable = true;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        playerHealth = GetComponent<PlayerHealth>();

        if (playerHealth == null)
            Debug.LogError("Falta el componente PlayerHealth en " + gameObject.name);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!isControllable) return;

        switch (collision.gameObject.tag)
        {
            case "Explosion":
            case "Enemy":
                TakeHit();
                break;
        }
    }

    void OnCollisionStay(Collision collision)
    {
        if (!isControllable) return;
        if (collision.gameObject.CompareTag("Enemy")) TakeHit();
    }

    /// Lo llaman también las balas enemigas
    public void TakeHit()
    {
        if (!isControllable || playerHealth == null) return;

        bool dead = playerHealth.TakeDamage(1);
        if (dead) Die();
    }

    private void Die()
    {
        isControllable = false;

        // 1. Fin de partida primero, para que nada pueda impedirlo
        if (GameManager.Instance != null) GameManager.Instance.GameOver();

        // 2. Bloquea al jugador
        PlayerMovement movement = GetComponent<PlayerMovement>();
        if (movement != null) movement.enabled = false;

        PlayerShooting shooting = GetComponent<PlayerShooting>();
        if (shooting != null) shooting.enabled = false;

        // 3. Efectos (todos opcionales)
        if (audioSource != null)
        {
            audioSource.Stop();
            if (collisionAudioClip != null) audioSource.PlayOneShot(collisionAudioClip);
        }

        if (collisionParticles != null) collisionParticles.Play();

        if (hideShipOnDeath)
        {
            foreach (MeshRenderer r in GetComponentsInChildren<MeshRenderer>())
                r.enabled = false;
        }
    }
}