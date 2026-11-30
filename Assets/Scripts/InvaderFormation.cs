using UnityEngine;

public class InvaderFormation : MonoBehaviour
{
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

    private int totalInvaders;
    private float direction = 1f;
    private float nextShot;
    private bool finished;

    void Start()
    {
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                GameObject inv = Instantiate(invaderPrefab, transform);
                float x = (c - (columns - 1) / 2f) * spacingX;
                float y = -r * spacingY;
                inv.transform.localPosition = new Vector3(x, y, 0f);
            }
        }
        totalInvaders = rows * columns;
        nextShot = Time.time + shootInterval;
    }

    void Update()
    {
        if (finished) return;
        if (GameManager.Instance != null && GameManager.Instance.IsOver) return;

        int alive = transform.childCount;
        if (alive == 0)
        {
            finished = true;
            if (GameManager.Instance != null) GameManager.Instance.Win();
            return;
        }

        // Cuantos menos quedan, más rápido
        float killedRatio = 1f - (float)alive / totalInvaders;
        float speed = baseSpeed + killedRatio * speedBoost;
        transform.position += Vector3.right * direction * speed * Time.deltaTime;

        CheckBounds();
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
        Transform shooter = transform.GetChild(Random.Range(0, alive));
        Instantiate(enemyBulletPrefab, shooter.position + Vector3.down * 0.5f, Quaternion.identity);
    }
}