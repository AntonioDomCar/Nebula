using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    [SerializeField] private InputAction shoot;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;   // hijo vacío colocado en la punta de la nave
    [SerializeField] private float fireRate = 0.25f;
    private int currentAmmo;
    private float nextFireTime;

    void OnEnable()  { shoot.Enable(); }
    void OnDisable() { shoot.Disable(); }

    [SerializeField] private int maxAmmo = 20;
    

    void Start()
    {
        currentAmmo = maxAmmo;
    }

    void Update()
    {
        if (shoot.IsPressed() && Time.time >= nextFireTime && currentAmmo > 0)
        {
            nextFireTime = Time.time + fireRate;
            currentAmmo--;
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            Debug.Log("Munición: " + currentAmmo);
        }
    }

    /// <summary>
    /// Adds ammo to the player's current ammo count, up to the maximum ammo limit. Returns true if ammo was added, false if the player is already at max ammo.
    /// </summary>
    /// <param name="amount"></param>
    /// <returns></returns>
    public bool AddAmmo(int amount)
    {
        if (currentAmmo >= maxAmmo) return false;

        currentAmmo = Mathf.Min(currentAmmo + amount, maxAmmo);
        Debug.Log("Munición: " + currentAmmo);
        return true;
    }
}