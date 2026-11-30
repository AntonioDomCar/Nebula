using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [SerializeField] private float speed = 6f;
    [SerializeField] private float lifetime = 5f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy")) return;
        if (other.isTrigger) return;

        if (other.CompareTag("Player"))
        {
            CollisionManager cm = other.GetComponentInParent<CollisionManager>();
            if (cm != null) cm.TakeHit();
        }

        Destroy(gameObject);
    }
}