using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    [SerializeField] private InputAction shoot;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;   // hijo vacío colocado en la punta de la nave
    [SerializeField] private float fireRate = 0.25f;

    private float nextFireTime;

    void OnEnable()  { shoot.Enable(); }
    void OnDisable() { shoot.Disable(); }

    void Update()
    {
        if (shoot.IsPressed() && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        }
    }
}