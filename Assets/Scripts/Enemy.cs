using UnityEngine;

public class Enemy : MonoBehaviour, IDamageable
{
    [SerializeField] private int lives = 3;
    [SerializeField] private int points = 10;
    [SerializeField] private GameObject explosionParticles; // prefab

    /// <summary>
    /// This method is called when the enemy takes damage. It decreases the enemy's lives by the specified amount (default is 1). If the lives reach zero or below, it triggers the Explode method, which handles the destruction of the enemy and plays explosion effects if available.
    /// </summary>
    /// <param name="amount"></param>
    public void TakeDamage(int amount = 1)
    {
        lives -= amount;
        if (lives <= 0) Explode();
    }

    /// <summary>
    /// This method is called when the enemy explodes. It instantiates the explosion particle effect at the enemy's position and destroys the enemy game object.
    /// </summary>
    

    private void Explode()
    {
        if (explosionParticles != null)
        {
            GameObject fx = Instantiate(explosionParticles, transform.position, Quaternion.identity);
            Destroy(fx, 2f);
        }
        if (GameManager.Instance != null) GameManager.Instance.AddScore(points);
        Destroy(gameObject);
    }
}