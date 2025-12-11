using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public EnemyAI enemy;
    public float speed = 3f;

    List<Vector3> path;
    int index = 0;
    bool moving = false;

    void Update()
    {
        if (moving)
        {
            transform.position = Vector3.MoveTowards(transform.position, path[index], speed * Time.deltaTime); // move 1 step

            if (Vector3.Distance(transform.position, path[index]) < 0.05f) // reach tile
            {
                index++;

                if (index >= path.Count) 
                {
                    moving = false;
                    GameManager.instance.StartEnemyTurn(); // enemy turn
                    enemy.MoveTowardsPlayer();             // enemy move
                }
            }
        }
    }

    public void MoveToPath(List<Vector3> p)
    {
        path = p;        // store path
        index = 0;       // start index
        moving = true;   // start moving
    }
}
