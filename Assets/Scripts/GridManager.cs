using UnityEngine;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance;

    public int gridWidth = 3;   // horizontal tiles
    public int gridHeight = 3;  // vertical tiles
    public float tileSize = 1f; // base tile size
    public Vector2[,] grid;
    public int MidColumn
{
    get { return gridWidth / 2; }
}
    void Start()
{
    Camera.main.orthographicSize =
        GridManager.Instance.gridHeight * GridManager.Instance.tileSize / 2f + 1f;
}


    void Awake()
    {
        Instance = this;
        grid = new Vector2[gridWidth, gridHeight];

        float totalWidth = (gridWidth - 1) * tileSize;
        float totalHeight = (gridHeight - 1) * tileSize;


        Vector2 origin = new Vector2(
            -totalWidth / 2f,
            -totalHeight / 2f
        );


        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                grid[x,y] = origin + new Vector2(x * tileSize, y * tileSize);
            }
        }
    }

    // Optional: allows dynamic scaling
    public void SetTileSize(float newTileSize)
    {
        tileSize = newTileSize;
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                grid[x, y] = new Vector2(x * tileSize, y * tileSize);
            }
        }
    }
}
