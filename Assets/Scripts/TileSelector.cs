using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class TileSelector : MonoBehaviour
{
    public Text tileText;          // tile ui
    public PlayerMovement player;
    public Pathfinder pathfinder;

    TileInfo lastTile = null;

    void Update()
    {
        if (!GameManager.instance.playerTurn)
            return;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (lastTile != null)
        {
            // reset normal tile
            if (!lastTile.isObstacle)
                lastTile.ResetColor();

            lastTile = null;
        }

        if (Physics.Raycast(ray, out hit))
        {
            TileInfo t = hit.collider.GetComponent<TileInfo>();

            if (t != null)
            {
                // hover color
                if (!t.isObstacle)
                    t.Highlight(Color.yellow);

                lastTile = t;

                tileText.text = "Tile: " + t.x + ", " + t.y;

                if (Input.GetMouseButtonDown(0))
                {
                    // block obstacle tile
                    if (t.isObstacle)
                        return;

                    t.Highlight(Color.green);

                    List<Vector3> p = pathfinder.FindPath(player.transform.position, hit.collider.transform.position);

                    if (p != null && p.Count > 0)
                    {
                        GameManager.instance.playerTurn = false;
                        player.MoveToPath(p);
                    }
                }
            }
        }
    }
}
