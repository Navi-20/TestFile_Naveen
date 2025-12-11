using System.Collections.Generic;
using UnityEngine;

public class Pathfinder : MonoBehaviour
{
    public GridManager grid; 

    public List<Vector3> FindPath(Vector3 startPos, Vector3 endPos)
    {
        TileInfo startTile = grid.GetTileAt(startPos); // start tile
        TileInfo endTile = grid.GetTileAt(endPos);     // end tile

        if (startTile == null || endTile == null)
            return null;

        Queue<TileInfo> q = new Queue<TileInfo>(); // bfs queue
        Dictionary<TileInfo, TileInfo> cameFrom = new Dictionary<TileInfo, TileInfo>(); // path store

        q.Enqueue(startTile);
        cameFrom[startTile] = null;

        while (q.Count > 0)
        {
            TileInfo current = q.Dequeue(); // next tile

            if (current == endTile) // reach target
                break;

            foreach (TileInfo n in grid.GetNeighbors(current)) // neighbour tiles
            {
                if (!cameFrom.ContainsKey(n))
                {
                    cameFrom[n] = current; // save parent
                    q.Enqueue(n);          // add next
                }
            }
        }

        if (!cameFrom.ContainsKey(endTile))
            return null;

        List<Vector3> path = new List<Vector3>(); 
        TileInfo t = endTile;

        while (t != null)
        {
            path.Add(new Vector3(t.x, 1, t.y)); // add tile
            cameFrom.TryGetValue(t, out t);     // move parent
        }

        path.Reverse(); 
        return path;
    }
}
