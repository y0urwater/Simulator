using UnityEngine;
using System.Collections.Generic;

public enum CellType
{
    Empty,
    Wall,
    Door
}

public struct DoorInfo
{
    public int x;
    public int z;
    public bool isOpened;
    public bool isOuterExit;
    public float[] rotation;
}

public class MapGrid : MonoBehaviour
{
    public const float Min = -5f;
    public const float Max = 5f;
    public const float CellSize = 0.4f;
    public const int GridCount = 26;

    private CellType[,] cells;
    private List<DoorInfo> doors;

    public void Initialize()
    {
        cells = new CellType[GridCount, GridCount];
        doors = new List<DoorInfo>();

        for (int x = 0; x < GridCount; x++)
        {
            for (int z = 0; z < GridCount; z++)
            {
                cells[x, z] = IsOuterWall(x, z) ? CellType.Wall : CellType.Empty;
            }
        }
    }

    public bool IsOuterWall(int x, int z)
    {
        return x == 0 || z == 0 || x == GridCount - 1 || z == GridCount - 1;
    }

    public Vector3 GetCellCenter(int x, int z)
    {
        float worldX = Min + (x * CellSize);
        float worldZ = Min + (z * CellSize);
        return new Vector3(worldX, 0.5f, worldZ);
    }
    public bool TryWorldToCell(Vector3 world, out int x, out int z)
    {
        x = Mathf.RoundToInt((world.x - Min) / CellSize);
        z = Mathf.RoundToInt((world.z - Min) / CellSize);
        if (x < 0 || z < 0 || x >= GridCount || z >= GridCount)
            return false;
        return true;
    }

    public CellType GetCellType(int x, int z)
    {
        return cells[x, z];
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
