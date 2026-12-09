using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public enum PowerUpType { Ammo, Health }

    [SerializeField] private PowerUpType type = PowerUpType.Ammo;
    [SerializeField] private int amount = 10;
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private float fallSpeed = 2f;
    [SerializeField] private float destroyBelowY = -7f;
    [SerializeField] private GameObject pickupParticles;   // opcional

    public PowerUpType Type => type;

    void Update()
    {
        // Gira sobre sí mismo
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime, Space.World);

        // Cae hacia abajo
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        // Si se escapa por abajo, desaparece
        if (transform.position.y < destroyBelowY)
            Destroy(gameObject);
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
                if (health != null) collected = health.Heal(amount);
                break;
        }

        // Si ya tenía todo al máximo, el power-up sigue cayendo
        if (!collected) return;

        if (pickupParticles != null)
        {
            GameObject fx = Instantiate(pickupParticles, transform.position, Quaternion.identity);
            Destroy(fx, 2f);
        }
        Destroy(gameObject);
    }
}