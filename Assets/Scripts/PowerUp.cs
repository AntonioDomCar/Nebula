using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public enum PowerUpType { Ammo, Health }

    [SerializeField] private PowerUpType type = PowerUpType.Ammo;
    [SerializeField] private int amount = 10;
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private GameObject pickupParticles; // opcional

    void Update()
    {
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        bool collected = false;

        switch (type)
        {
            case PowerUpType.Ammo:
                PlayerShooting shooting = other.GetComponentInParent<PlayerShooting>();
                if (shooting != null) collected = shooting.AddAmmo(amount);
                break;

            case PowerUpType.Health:
                PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
                if (health != null) collected = health.TakeDamage(-amount);
                break;
        }

        // Si ya tenía todo al máximo, el power-up se queda en su sitio
        if (!collected) return;

        if (pickupParticles != null)
        {
            GameObject fx = Instantiate(pickupParticles, transform.position, Quaternion.identity);
            Destroy(fx, 2f);
        }
        Destroy(gameObject);
    }
}