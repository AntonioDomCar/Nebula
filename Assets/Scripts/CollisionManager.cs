using System;
using UnityEngine;

public class CollisionManager : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioClip collisionAudioClip;
    [SerializeField] private AudioClip successAudioClip;

    [Header("Particle System")]
    [SerializeField] private ParticleSystem collisionParticles;
    [SerializeField] private ParticleSystem successParticles;

    private AudioSource audioSource;

    bool isControllable = true;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    /// <summary>
    /// This method is called when the player collides with another object. It checks if the player is controllable and then determines the type of collision based on the tag of the collided object. Depending on the tag, it either logs a message, manages a successful landing, handles a collision with an explosion, or processes a hit from an enemy.
    /// </summary>
    /// <param name="collision"></param>
    void OnCollisionEnter(Collision collision)
    {
        if (!isControllable) return;
        
        switch (collision.gameObject.tag)
        {
            case "LaunchPad":
                Debug.Log("Launch pad collision detected.");
                break;
            case "LandingPad":
                ManageCollision(successAudioClip, successParticles);
                break;
            case "Explosion":
                ManageCollision(collisionAudioClip, collisionParticles);
                break;
            case "Enemy":
                HandleEnemyHit();
                break;
            default:
                break;
        }
    }
        /// <summary>
        /// This method is called when the player stays in collision with an object. It checks if the player is controllable and if the collided object is tagged as "Enemy". If both conditions are met, it calls the HandleEnemyHit method to process the collision with the enemy.
        /// </summary>
        /// <param name="collision"></param>
        void OnCollisionStay(Collision collision)
    {
        if (!isControllable) return;
        if (collision.gameObject.CompareTag("Enemy"))
            HandleEnemyHit();
    }
        /// <summary>
        /// This method handles the logic when the player collides with an enemy. It calls the TakeDamage method from the PlayerHealth component to reduce the player's health. If the player is dead after taking damage, it calls the ManageCollision method to handle the collision effects such as playing audio and particle effects.
        /// </summary>
        private void HandleEnemyHit()
    {
        bool dead = GetComponent<PlayerHealth>().TakeDamage(1);
        if (dead)
            ManageCollision(collisionAudioClip, collisionParticles);
    }
    /// <summary>
    /// This method manages the collision effects when the player collides with an object. It stops the player's control, plays the specified audio clip, triggers the specified particle system, and disables the PlayerMovement component to prevent further movement.
    /// </summary>
    /// <param name="audioClip"></param>
    /// <param name="particleSystem"></param>
    private void ManageCollision(AudioClip audioClip, ParticleSystem particleSystem)
    {
        isControllable = false;
        audioSource.Stop();
        audioSource.PlayOneShot(audioClip);
        particleSystem.Play();
        GetComponent<PlayerMovement>().enabled = false;
    }
    

    
}
