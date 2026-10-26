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
            default:
                break;
        }
    }

    private void ManageCollision(AudioClip audioClip, ParticleSystem particleSystem)
    {
        isControllable = false;
        audioSource.Stop();
        audioSource.PlayOneShot(audioClip);
        particleSystem.Play();
        GetComponent<PlayerMovement>().enabled = false;
    }
    

    
}
