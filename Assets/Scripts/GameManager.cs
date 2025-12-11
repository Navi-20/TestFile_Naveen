using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance; // game ref

    public bool playerTurn = true;  // player turn 
    public bool enemyTurn = false;  // enemy turn 

    void Awake()
    {
        instance = this; 
    }

    public void StartEnemyTurn()
    {
        playerTurn = false; // stop player
        enemyTurn = true;   // enemy turn
    }

    public void EndEnemyTurn()
    {
        enemyTurn = false;  // stop enemy
        playerTurn = true;  // player turn
    }
}
