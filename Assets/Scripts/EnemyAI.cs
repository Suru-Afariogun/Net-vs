using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public int gridX = 2;
    public int gridY = 1;
    public float actionDelay = 0.8f;
    float timer;

    public GameObject projectilePrefab;
    public bool isPlayer = false;

    void Start()
    {
        UpdatePosition();
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= actionDelay)
        {
            timer = 0;
            Act();
        }
    }

    void Act()
    {
        if (Random.value > 0.5f)
            Shoot();
        else
            MoveRandom();
    }

    void MoveRandom()
{
    int dir = Random.Range(0, 3);

    if (dir == 0) gridY++;       // up
    else if (dir == 1) gridY--;  // down
    else if (dir == 2) gridX++;  // forward (enemy side)

    UpdatePosition();
}



   void UpdatePosition()
{
    int minX = GridManager.Instance.MidColumn;
    int maxX = GridManager.Instance.grid.GetLength(0) - 1;
    int maxY = GridManager.Instance.grid.GetLength(1) - 1;

    gridX = Mathf.Clamp(gridX, minX, maxX);
    gridY = Mathf.Clamp(gridY, 0, maxY);

    transform.position = GridManager.Instance.grid[gridX, gridY];
}


    void Shoot()
    {
        if (projectilePrefab == null) return;

        float offset = GridManager.Instance.tileSize / 2f;
        Vector2 spawnPos = (Vector2)transform.position + (isPlayer ? Vector2.right : Vector2.left) * offset;

        GameObject proj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);

        Projectile p = proj.GetComponent<Projectile>();
        if (p != null)
            p.direction = isPlayer ? Vector2.right : Vector2.left;

        Collider2D shooterCol = GetComponent<Collider2D>();
        Collider2D projCol = proj.GetComponent<Collider2D>();
        if (shooterCol != null && projCol != null)
            Physics2D.IgnoreCollision(shooterCol, projCol);
    }
}
