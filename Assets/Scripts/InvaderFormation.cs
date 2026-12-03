using System.Collections;
using DG.Tweening;
using UnityEngine;

public class InvaderFormation : MonoBehaviour
{

    public enum EntryPattern { FromTop, FromSides, Spiral }

    [Header("Entry")]
    [SerializeField] private EntryPattern entryPattern = EntryPattern.FromSides;
    [SerializeField] private float entryDuration = 1.2f;
    [SerializeField] private float entryDelayPerInvader = 0.08f;
    [SerializeField] private bool autoStart = false;  // false si hay diálogo antes

    [Header("Spawn")]
    [SerializeField] private GameObject invaderPrefab;
    [SerializeField] private int rows = 4;
    [SerializeField] private int columns = 8;
    [SerializeField] private float spacingX = 1.5f;
    [SerializeField] private float spacingY = 1.2f;

    [Header("Movement")]
    [SerializeField] private float baseSpeed = 1.5f;
    [SerializeField] private float speedBoost = 3f;   // velocidad extra cuando quedan pocos
    [SerializeField] private float stepDown = 0.6f;
    [SerializeField] private float minX = -8f;
    [SerializeField] private float maxX = 8f;
    [SerializeField] private float loseY = -3f;       // si un invasor baja de aquí, pierdes

    [Header("Shooting")]
    [SerializeField] private GameObject enemyBulletPrefab;
    [SerializeField] private float shootInterval = 1.2f;

    [Header("Behaviour")]
    [SerializeField] private bool stationary = true;   // true = se quedan quietos
    [SerializeField, Range(0f, 1f)] private float aimedShotChance = 0.5f;

    private Transform player;
    private int totalInvaders;
    private float direction = 1f;
    private float nextShot;
    private bool finished;
    private bool waveActive;   // true cuando acaba la entrada

    void Start()
    {

        PlayerMovement pm = FindAnyObjectByType<PlayerMovement>();
        if (pm != null) player = pm.transform;

        SpawnInvaders();
        totalInvaders = rows * columns;
        if (autoStart) BeginWave();
    }

    void Update()
    {
        if (!waveActive || finished) return;
        if (GameManager.Instance != null && GameManager.Instance.IsOver) return;

        int alive = transform.childCount;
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

        HandleShooting(alive);
    }

    private void CheckBounds()
    {
        bool hitEdge = false;
        bool reachedBottom = false;

        foreach (Transform inv in transform)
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

    private void HandleShooting(int alive)
    {
        if (enemyBulletPrefab == null || Time.time < nextShot) return;

        nextShot = Time.time + shootInterval;
        Transform shooter = PickShooter(alive);
        if (shooter != null)
            Instantiate(enemyBulletPrefab, shooter.position + Vector3.down * 0.5f, Quaternion.identity);
    }

    private Transform PickShooter(int alive)
    {
        // A veces dispara el invasor que está más cerca de la X del jugador
        if (player != null && Random.value < aimedShotChance)
        {
            Transform best = null;
            float bestDist = float.MaxValue;
            foreach (Transform inv in transform)
            {
                float d = Mathf.Abs(inv.position.x - player.position.x);
                if (d < bestDist) { bestDist = d; best = inv; }
            }
            return best;
        }
        return transform.GetChild(Random.Range(0, alive));
    }
    private void SpawnInvaders()
    {
        // Elimina cualquier hijo que ya estuviera dentro del contenedor
        foreach (Transform child in transform)
            Destroy(child.gameObject);

        for (int r = 0; r < rows; r++)
            for (int c = 0; c < columns; c++)
            {
                GameObject inv = Instantiate(invaderPrefab, transform);
                float x = (c - (columns - 1) / 2f) * spacingX;
                float y = -r * spacingY;
                inv.transform.localPosition = new Vector3(x, y, 0f);
                inv.SetActive(false);
            }
    }

    /// Llamar al terminar el diálogo
    public void BeginWave()
    {
        StartCoroutine(EntryRoutine());
    }

    private IEnumerator EntryRoutine()
    {
        int i = 0;
        foreach (Transform inv in transform)
        {
            Vector3 target = inv.localPosition;
            Vector3 start = GetStartPosition(inv, i);

            inv.localPosition = start;
            inv.gameObject.SetActive(true);

            inv.DOLocalMove(target, entryDuration)
               .SetEase(Ease.OutBack)
               .SetLink(inv.gameObject);

            i++;
            yield return new WaitForSeconds(entryDelayPerInvader);
        }

        yield return new WaitForSeconds(entryDuration);
        nextShot = Time.time + shootInterval;

        foreach (Transform inv in transform)
        {
            inv.DOLocalMoveY(inv.localPosition.y + 0.15f, 1f + Random.Range(0f, 0.5f))
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine)
            .SetLink(inv.gameObject);
        }

        waveActive = true;
    }

    private Vector3 GetStartPosition(Transform inv, int index)
    {
        Vector3 target = inv.localPosition;

        switch (entryPattern)
        {
            case EntryPattern.FromTop:
                return new Vector3(target.x, target.y + 12f, 0f);

            case EntryPattern.FromSides:
                // Filas pares entran por la izquierda e impares por la derecha
                int row = Mathf.RoundToInt(-target.y / spacingY);
                float side = (row % 2 == 0) ? -1f : 1f;
                return new Vector3(side * 18f, target.y, 0f);

            case EntryPattern.Spiral:
                float angle = index * 0.5f;
                return new Vector3(Mathf.Cos(angle) * 14f, Mathf.Sin(angle) * 10f, 0f);
        }
        return target;
    }
}