using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Input Actions")] 
    [SerializeField] private InputAction thrust;
    [SerializeField] private InputAction rotation;

    [Header("Movement Settings")]
    [SerializeField] private float moveForce = 10f;
    [SerializeField] private float rotationForce = 2.5f;

    [Header("Particles System")]
    [SerializeField] private ParticleSystem thrustParticles;
    [SerializeField] private ParticleSystem leftthrustParticles;
    [SerializeField] private ParticleSystem rightthrustParticles;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip thrustAudioClip;


    Rigidbody rb;
    AudioSource audioSource;

    void OnEnable()
    {
        thrust.Enable();
        rotation.Enable();  
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }
    
    void FixedUpdate()
    {
        ProcessThurst();
        ProcessRotation();
    }

    /// <summary>
    /// Processes the rotation input, determining whether to rotate left, right, or stop rotating based on the input action's value. It also manages the corresponding particle effects for rotation.
    /// </summary>
    private void ProcessRotation()
    {
    rb.freezeRotation = true; //take manual control of rotation

        float rotationValue = rotation.ReadValue<float>();
        if (rotationValue < 0)
        {
            RotateRight();
        }
        else if (rotationValue > 0)
        {
            RotateLeft();
        }
        else
        {
            stopRotating();
        }
    }

    /// <summary>
    /// Stops the rotation of the player by stopping the left and right thrust particle effects.
    /// </summary>
    private void stopRotating()
    {
        leftthrustParticles.Stop();
        rightthrustParticles.Stop();
    }

    /// <summary>
    /// Rotates the player to the left by applying a rotation around the forward axis and manages the corresponding particle effects.
    /// </summary>
    private void RotateLeft()
    {
        transform.Rotate(Vector3.back * rotationForce);
        if(!leftthrustParticles.isPlaying)
        {
            leftthrustParticles.Play();
            rightthrustParticles.Stop();
        }
    }

    /// <summary>
    /// Rotates the player to the right by applying a rotation around the forward axis and manages the corresponding particle effects.
    /// </summary>
    private void RotateRight()
    {
        transform.Rotate(Vector3.forward * rotationForce);
        if(!rightthrustParticles.isPlaying)
        {
            rightthrustParticles.Play();
            leftthrustParticles.Stop();
        }
    }

    /// <summary>
    /// Processes the thrust input, determining whether to start or stop thrusting based on the input action's state.
    /// </summary>
    void ProcessThurst()
    {
        if (thrust.IsPressed()){
            StartThrusting();

        }else{
            StopThrusting();
        }

    }

    /// <summary>
    /// Starts the thrusting action, applying force to the Rigidbody and activating particle effects and audio playback.
    /// </summary>
    private void StartThrusting()
    {
        //Active partciles, active sound
        rb.AddRelativeForce(Vector3.up * moveForce);

        if(!thrustParticles.isPlaying)
        {
            thrustParticles.Play();
        }

        if(!audioSource.isPlaying)
        {
            audioSource.PlayOneShot(thrustAudioClip);
        }
    }

    /// <summary>
    /// Stops the thrusting action, including stopping the particle effects and audio playback.
    /// </summary>
    private void StopThrusting()
    {
        //TODO: Stop particles, Stop Sound
        thrustParticles.Stop();
        audioSource.Stop();
      /*  throw new NotImplementedException();*/
    }
}