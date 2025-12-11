using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour, AIInterface
{
    public Transform player;      // player ref
    public Pathfinder pathfinder; // path finder
    public float speed = 3f;

    List<Vector3> path; // enemy path
    int index = 0;
    bool moving = false;

    void Update()
    {
        if (moving)
        {
            transform.position = Vector3.MoveTowards(transform.position, path[index], speed * Time.deltaTime); // enemy move

            if (Vector3.Distance(transform.position, path[index]) < 0.05f) // reach tile
            {
                index++;

                if (index >= path.Count) // stop move
                {
                    moving = false;
                    GameManager.instance.EndEnemyTurn(); // give turn back
                }
            }
        }
    }

    public void MoveTowardsPlayer()
    {
        List<Vector3> p = pathfinder.FindPath(transform.position, player.position); // calc path

        if (p == null || p.Count < 2) // no valid move
        {
            GameManager.instance.EndEnemyTurn();
            return;
        }

        path = new List<Vector3>();
        path.Add(p[1]); // move one step
        index = 0;
        moving = true;
    }

    public void TakeTurn()
    {
        MoveTowardsPlayer(); // enemy action
    }
}
