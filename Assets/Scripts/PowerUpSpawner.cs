using UnityEngine;

public class PowerUpSpawner : MonoBehaviour
{
    [System.Serializable]
    public class SpawnEntry
    {
        public GameObject prefab;
        public float firstDelay = 10f;   // segundos hasta el primero
        public float interval = 15f;     // segundos entre los siguientes
        [HideInInspector] public float timer;
    }

    [Header("Objetos")]
    [SerializeField] private SpawnEntry[] entries;

    [Header("Zona de aparición")]
    [SerializeField] private float minX = -9f;
    [SerializeField] private float maxX = 9f;
    [SerializeField] private float spawnY = 7f;

    [Header("Opciones")]
    [SerializeField] private bool autoStart = false;        // false si hay tutorial antes
    [SerializeField] private bool skipIfNotNeeded = true;   // no suelta munición/vida si el jugador no la necesita

    private bool running;
    private PlayerShooting shooting;
    private PlayerHealth health;

    void Start()
    {
        shooting = FindAnyObjectByType<PlayerShooting>();
        health = FindAnyObjectByType<PlayerHealth>();

        if (autoStart) StartSpawning();
    }

    /// Llamar al terminar el diálogo
    public void StartSpawning()
    {
        running = true;
        foreach (SpawnEntry e in entries) e.timer = e.firstDelay;
    }

    void Update()
    {
        if (!running) return;
        if (GameManager.Instance != null && GameManager.Instance.IsOver) return;

        foreach (SpawnEntry e in entries)
        {
            e.timer -= Time.deltaTime;
            if (e.timer > 0f) continue;

            e.timer = e.interval;
            if (e.prefab != null && (!skipIfNotNeeded || IsNeeded(e.prefab)))
                Spawn(e.prefab);
        }
    }

    private void Spawn(GameObject prefab)
    {
        Vector3 pos = new Vector3(Random.Range(minX, maxX), spawnY, 0f);
        Instantiate(prefab, pos, Quaternion.identity);
    }

    private bool IsNeeded(GameObject prefab)
    {
        PowerUp p = prefab.GetComponent<PowerUp>();
        if (p == null) return true;

        switch (p.Type)
        {
            case PowerUp.PowerUpType.Ammo:
                return shooting == null || shooting.CurrentAmmo < shooting.MaxAmmo;
            case PowerUp.PowerUpType.Health:
                return health == null || health.Lives < health.MaxLives;
        }
        return true;
    }

    // Muestra la zona de aparición en la Scene
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(new Vector3(minX, spawnY, 0f), new Vector3(maxX, spawnY, 0f));
    }
}