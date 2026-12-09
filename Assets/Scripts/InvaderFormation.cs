using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class InvaderFormation : MonoBehaviour
{
    public enum EntryPattern { FromTop, FromSides, Spiral }

    [Header("Entry")]
    [SerializeField] private EntryPattern entryPattern = EntryPattern.FromSides;
    [SerializeField] private float entryDuration = 1.2f;
    [SerializeField] private float entryDelayPerInvader = 0.08f;
    [SerializeField] private bool autoStart = false;   // false si hay diálogo antes

    [Header("Spawn")]
    [SerializeField] private GameObject invaderPrefab;
    [SerializeField] private int rows = 3;
    [SerializeField] private int columns = 6;
    [SerializeField] private float spacingX = 2.5f;
    [SerializeField] private float spacingY = 1.5f;

    [Header("Behaviour")]
    [SerializeField] private bool stationary = true;   // true = se quedan quietos
    [SerializeField, Range(0f, 1f)] private float aimedShotChance = 0.5f;

    [Header("Movement (solo si Stationary está desmarcado)")]
    [SerializeField] private float baseSpeed = 1.5f;
    [SerializeField] private float speedBoost = 3f;
    [SerializeField] private float stepDown = 0.4f;
    [SerializeField] private float minX = -9f;
    [SerializeField] private float maxX = 9f;
    [SerializeField] private float loseY = -3.5f;

    [Header("Shooting")]
    [SerializeField] private GameObject enemyBulletPrefab;
    [SerializeField] private float shootInterval = 2f;

    private readonly List<Transform> invaders = new List<Transform>();
    private readonly Dictionary<int, Transform> frontline = new Dictionary<int, Transform>();

    private Transform player;
    private int totalInvaders;
    private int lastAlive = -1;
    private float direction = 1f;
    private float nextShot;
    private bool finished;
    private bool waveActive;   // true cuando acaba la entrada

    void Start()
    {
        PlayerMovement pm = FindAnyObjectByType<PlayerMovement>();
        if (pm != null) player = pm.transform;

        SpawnInvaders();
        if (autoStart) BeginWave();
    }

    void Update()
    {
        if (!waveActive || finished) return;
        if (GameManager.Instance != null && GameManager.Instance.IsOver) return;

        invaders.RemoveAll(i => i == null);   // quita los destruidos
        int alive = invaders.Count;

        if (alive != lastAlive)
        {
            lastAlive = alive;
            Debug.Log("Invasores vivos: " + alive);
        }

        if (alive == 0)
        {
            finished = true;
            if (GameManager.Instance != null) GameManager.Instance.Win();
            return;
        }

        if (!stationary)
        {
            float killedRatio = 1f - (float)alive / totalInvaders;
            float speed = baseSpeed + killedRatio * speedBoost;
            transform.position += Vector3.right * direction * speed * Time.deltaTime;
            CheckBounds();
        }

        HandleShooting();
    }

    // ---------- Creación y entrada ----------

    private void SpawnInvaders()
    {
        // Elimina cualquier hijo que ya estuviera dentro del contenedor
        foreach (Transform child in transform)
            Destroy(child.gameObject);

        invaders.Clear();

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                GameObject go = Instantiate(invaderPrefab, transform);
                float x = (c - (columns - 1) / 2f) * spacingX;
                float y = -r * spacingY;
                go.transform.localPosition = new Vector3(x, y, 0f);
                go.SetActive(false);   // oculto hasta que le toque entrar
                invaders.Add(go.transform);
            }
        }

        totalInvaders = invaders.Count;
    }

    /// Llamar al terminar el diálogo
    public void BeginWave()
    {
        StartCoroutine(EntryRoutine());
    }

    private IEnumerator EntryRoutine()
    {
        List<Transform> entering = new List<Transform>(invaders);

        for (int i = 0; i < entering.Count; i++)
        {
            Transform inv = entering[i];
            if (inv == null) continue;   // por si lo han matado durante la entrada

            Vector3 target = inv.localPosition;
            inv.localPosition = GetStartPosition(target, i);
            inv.gameObject.SetActive(true);

            inv.DOLocalMove(target, entryDuration)
               .SetEase(Ease.OutBack)
               .SetLink(inv.gameObject);

            yield return new WaitForSeconds(entryDelayPerInvader);
        }

        yield return new WaitForSeconds(entryDuration);
        nextShot = Time.time + shootInterval;

        // Balanceo suave para que parezcan vivos
        foreach (Transform inv in invaders)
        {
            if (inv == null) continue;

            inv.DOLocalMoveY(inv.localPosition.y + 0.15f, 1f + Random.Range(0f, 0.5f))
               .SetLoops(-1, LoopType.Yoyo)
               .SetEase(Ease.InOutSine)
               .SetLink(inv.gameObject);
        }

        waveActive = true;
    }

    private Vector3 GetStartPosition(Vector3 target, int index)
    {
        switch (entryPattern)
        {
            case EntryPattern.FromTop:
                return new Vector3(target.x, target.y + 12f, 0f);

            case EntryPattern.FromSides:
                int row = Mathf.RoundToInt(-target.y / spacingY);
                float side = (row % 2 == 0) ? -1f : 1f;
                return new Vector3(side * 18f, target.y, 0f);

            case EntryPattern.Spiral:
                float angle = index * 0.5f;
                return new Vector3(Mathf.Cos(angle) * 14f, Mathf.Sin(angle) * 10f, 0f);
        }
        return target;
    }

    // ---------- Movimiento lateral (opcional) ----------

    private void CheckBounds()
    {
        bool hitEdge = false;
        bool reachedBottom = false;

        foreach (Transform inv in invaders)
        {
            if ((direction > 0 && inv.position.x > maxX) || (direction < 0 && inv.position.x < minX))
                hitEdge = true;
            if (inv.position.y < loseY)
                reachedBottom = true;
        }

        if (hitEdge)
        {
            direction *= -1f;
            transform.position += Vector3.down * stepDown;
        }

        if (reachedBottom)
        {
            finished = true;
            if (GameManager.Instance != null) GameManager.Instance.GameOver();
        }
    }

    // ---------- Disparo ----------

    private void HandleShooting()
    {
        if (enemyBulletPrefab == null || Time.time < nextShot) return;

        Transform shooter = PickShooter();
        if (shooter == null) return;

        nextShot = Time.time + shootInterval;

        // La bala sale justo por debajo del collider del invasor
        Collider shooterCol = shooter.GetComponent<Collider>();
        float offset = shooterCol != null ? shooterCol.bounds.extents.y + 0.2f : 0.7f;

        Vector3 pos = shooter.position;
        pos.z = 0f;
        pos += Vector3.down * offset;

        GameObject bullet = Instantiate(enemyBulletPrefab, pos, Quaternion.identity);

        // La bala ignora los colliders de quien la dispara
        Collider bulletCol = bullet.GetComponent<Collider>();
        if (bulletCol != null)
        {
            foreach (Collider c in shooter.GetComponentsInChildren<Collider>())
                Physics.IgnoreCollision(bulletCol, c);
        }
    }

    // El invasor más bajo de cada columna = el que no tiene a nadie delante
    private void UpdateFrontline()
    {
        frontline.Clear();

        foreach (Transform inv in invaders)
        {
            if (inv == null || !inv.gameObject.activeInHierarchy) continue;

            int column = Mathf.RoundToInt(inv.localPosition.x / spacingX);

            if (!frontline.TryGetValue(column, out Transform current) ||
                inv.localPosition.y < current.localPosition.y)
            {
                frontline[column] = inv;
            }
        }
    }

    private Transform PickShooter()
    {
        UpdateFrontline();
        if (frontline.Count == 0) return null;

        // A veces dispara el de la primera línea más cercano a la X del jugador
        if (player != null && Random.value < aimedShotChance)
        {
            Transform best = null;
            float bestDist = float.MaxValue;

            foreach (Transform inv in frontline.Values)
            {
                float d = Mathf.Abs(inv.position.x - player.position.x);
                if (d < bestDist) { bestDist = d; best = inv; }
            }
            return best;
        }

        // Si no, uno cualquiera de la primera línea
        int pick = Random.Range(0, frontline.Count);
        int i = 0;
        foreach (Transform inv in frontline.Values)
        {
            if (i++ == pick) return inv;
        }
        return null;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;      // línea de derrota
        Gizmos.DrawLine(new Vector3(minX, loseY, 0f), new Vector3(maxX, loseY, 0f));
    }
}