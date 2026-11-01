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
        transform.Translate(Vector3.up * speed * Time.deltaTime);
    }

   void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("Player")) return;

    Enemy enemy = other.GetComponentInParent<Enemy>();
    if (enemy != null)
        enemy.TakeDamage(1);

    Destroy(gameObject);
}
}