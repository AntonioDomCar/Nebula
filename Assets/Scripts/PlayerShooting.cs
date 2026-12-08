using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputAction shoot;

    [Header("Shooting")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 0.25f;

    [Header("Ammo")]
    [SerializeField] private int maxAmmo = 20;

    public event Action<int, int> OnAmmoChanged;   // (munición actual, munición máxima)
    public int CurrentAmmo => currentAmmo;
    public int MaxAmmo => maxAmmo;

    private int currentAmmo;
    private float nextFireTime;

    void Awake()
    {
        currentAmmo = maxAmmo;
    }

    void OnEnable()  { shoot.Enable(); }
    void OnDisable() { shoot.Disable(); }

    void Update()
    {
        if (shoot.IsPressed() && Time.time >= nextFireTime && currentAmmo > 0)
            Shoot();
    }

    private void Shoot()
    {
        if (bulletPrefab == null)
        {
            Debug.LogError("Falta asignar el Bullet Prefab en PlayerShooting");
            return;
        }

        nextFireTime = Time.time + fireRate;
        currentAmmo--;
        OnAmmoChanged?.Invoke(currentAmmo, maxAmmo);

        Vector3 spawnPos = (firePoint != null ? firePoint.position : transform.position);
        spawnPos.z = 0f;
        Instantiate(bulletPrefab, spawnPos, Quaternion.identity);
    }

    /// Devuelve true si se ha recargado (false si ya estaba llena)
    public bool AddAmmo(int amount)
    {
        if (currentAmmo >= maxAmmo) return false;

        currentAmmo = Mathf.Min(currentAmmo + amount, maxAmmo);
        OnAmmoChanged?.Invoke(currentAmmo, maxAmmo);
        return true;
    }
}