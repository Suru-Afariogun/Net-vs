using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public int gridX = 0;
    public int gridY = 1;
    public float moveCooldown = 0.15f;
    float lastMoveTime;

    public GameObject projectilePrefab;
    public bool isPlayer = true;

    PlayerInputActions input;

    void Awake()
    {
        input = new PlayerInputActions();
    }

    void OnEnable()
    {
        input.Gameplay.Enable();
        input.Gameplay.Shoot.performed += OnShoot;
    }

    void OnDisable()
    {
        input.Gameplay.Shoot.performed -= OnShoot;
        input.Gameplay.Disable();
    }

    void Start()
    {
        UpdatePosition();
    }

    void Update()
    {
        if (Time.time - lastMoveTime < moveCooldown) return;

        Vector2 move = input.Gameplay.Move.ReadValue<Vector2>();

        if (move.y > 0.5f) Move(0, 1);
        else if (move.y < -0.5f) Move(0, -1);
        else if (move.x > 0.5f) Move(1, 0);
        else if (move.x < -0.5f) Move(-1, 0);
    }

    void Move(int x, int y)
{
    int maxX = GridManager.Instance.MidColumn - 1; // player side only
    int maxY = GridManager.Instance.grid.GetLength(1) - 1;

    gridX = Mathf.Clamp(gridX + x, 0, maxX);
    gridY = Mathf.Clamp(gridY + y, 0, maxY);

    UpdatePosition();
    lastMoveTime = Time.time;
}

    void UpdatePosition()
    {
        transform.position = GridManager.Instance.grid[gridX, gridY];
    }

    void OnShoot(InputAction.CallbackContext ctx)
    {
        Shoot();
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
