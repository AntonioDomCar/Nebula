using UnityEngine;

public class ExplosiveObject : MonoBehaviour, IDamageable
{
    [SerializeField] private int lives = 1;
    [SerializeField] private float radius = 4f;
    [SerializeField] private int damage = 2;
    [SerializeField] private float pushForce = 500f;
    [SerializeField] private GameObject explosionParticles;

    private bool exploded;

    public void TakeDamage(int amount = 1)
    {
        if (exploded) return;

        lives -= amount;
        if (lives <= 0) Explode();
    }

    private void Explode()
    {
        exploded = true;

        if (explosionParticles != null)
        {
            GameObject fx = Instantiate(explosionParticles, transform.position, Quaternion.identity);
            Destroy(fx, 2f);
        }

        // Daña a todo lo que esté dentro del radio (enemigos y otros explosivos = reacción en cadena)
        Collider[] hits = Physics.OverlapSphere(transform.position, radius);
        foreach (Collider hit in hits)
        {
            if (hit.transform == transform) continue;

            IDamageable target = hit.GetComponentInParent<IDamageable>();
            if (target != null) target.TakeDamage(damage);

            Rigidbody rb = hit.attachedRigidbody;
            if (rb != null && !rb.isKinematic)
                rb.AddExplosionForce(pushForce, transform.position, radius);
        }

        Destroy(gameObject);
    }

    // Dibuja el radio en la Scene para ajustarlo
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}