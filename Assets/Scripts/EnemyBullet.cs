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
        if (other.isTrigger) return;
        if (other.GetComponentInParent<Enemy>() != null) return;   // ignora a los invasores

        Debug.Log("Bala enemiga chocó con: " + other.name, other); // chivato

        CollisionManager cm = other.GetComponentInParent<CollisionManager>();
        if (cm != null) cm.TakeHit();

        Destroy(gameObject);
    }
}