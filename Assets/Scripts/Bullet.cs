using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private float lifetime = 3f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        // Siempre hacia arriba en el mundo, sin depender de la rotación del FirePoint
        transform.Translate(Vector3.up * speed * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger) return;
        if (other.GetComponentInParent<PlayerHealth>() != null) return;   // ignora la propia nave

        Debug.Log("Bala del jugador chocó con: " + other.name, other);    // chivato: bórralo luego

        IDamageable target = other.GetComponentInParent<IDamageable>();
        if (target != null) target.TakeDamage(1);

        Destroy(gameObject);
    }
}