using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public GameObject tilePrefab;

    public TileInfo[,] tiles = new TileInfo[10, 10];
    public bool[,] obstacles = new bool[10, 10];

    void Start()
    {
        MakeGrid();         // create tiles
        MakeRandomMaze();   // pick obstacles
        MakeObstacles();    // place obstacles
    }

    void MakeGrid()
    {
        for (int x = 0; x < 10; x++)
        {
            for (int y = 0; y < 10; y++)
            {
                GameObject t = Instantiate(tilePrefab, new Vector3(x, 0, y), Quaternion.identity);
                TileInfo info = t.GetComponent<TileInfo>();
                info.x = x;
                info.y = y;

                tiles[x, y] = info; // store tile
            }
        }
    }

    void MakeRandomMaze()
    {
        for (int x = 0; x < 10; x++)
        {
            for (int y = 0; y < 10; y++)
            {
                // safe player start
                if (x == 0 && y == 0)
                    continue;

                // safe enemy start
                if (x == 9 && y == 9)
                    continue;

                // random block
                if (Random.value < 0.25f)
                {
                    obstacles[x, y] = true;
                }
            }
        }

        // open path spots
        obstacles[1, 0] = false;
        obstacles[0, 1] = false;

        obstacles[8, 9] = false;
        obstacles[9, 8] = false;

        obstacles[4, 4] = false;
        obstacles[5, 4] = false;
        obstacles[5, 5] = false;
    }

    void MakeObstacles()
    {
        for (int x = 0; x < 10; x++)
        {
            for (int y = 0; y < 10; y++)
            {
                if (obstacles[x, y])
                {
                    // make sphere block
                    GameObject s = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    s.transform.position = new Vector3(x, 1f, y);
                    s.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);

                    // sphere color
                    s.GetComponent<Renderer>().material.color = new Color(0.2f, 0.2f, 0.2f);

                    tiles[x, y].isObstacle = true; // tile blocked

                    // tile color
                    tiles[x, y].Highlight(new Color(0.4f, 0.4f, 0.4f));
                }
            }
        }
    }

    public TileInfo GetTileAt(Vector3 p)
    {
        int x = Mathf.RoundToInt(p.x);
        int y = Mathf.RoundToInt(p.z);

        if (x < 0 || x > 9 || y < 0 || y > 9)
            return null;

        return tiles[x, y]; // return tile
    }

    public List<TileInfo> GetNeighbors(TileInfo t)
    {
        List<TileInfo> list = new List<TileInfo>();

        AddNeighbor(t.x + 1, t.y, list);
        AddNeighbor(t.x - 1, t.y, list);
        AddNeighbor(t.x, t.y + 1, list);
        AddNeighbor(t.x, t.y - 1, list);

        return list; // return neighbor list
    }

    void AddNeighbor(int x, int y, List<TileInfo> list)
    {
        if (x < 0 || x > 9 || y < 0 || y > 9)
            return;

        if (obstacles[x, y]) // skip blocked
            return;

        list.Add(tiles[x, y]); 
    }
}
