using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Logic")]
    public int lineSize = 5;
    public GameObject enemyObj;
    public Vector2 upperLeftPos;
    public Vector2 gridSize;

    private ArrayList enemyGrid = new ArrayList();

    [Header("Sprites")]
    public RuntimeAnimatorController[] enemies;
    //public RuntimeAnimatorController player;
    //public RuntimeAnimatorController missile;
    //public RuntimeAnimatorController boss;

    RuntimeAnimatorController GetEnemySprite(int i)
    {
        return enemies[i];
    }

    void InstantiateEnemies()
    {
        for (int x = 0; x < gridSize.x; x++)
        {
            for (int y = 0; y < gridSize.y; y++)
            {
                GameObject e = Instantiate(enemyObj, new Vector3(upperLeftPos.x + (x * 2), upperLeftPos.y - y, 0), this.transform.rotation);
                e.GetComponent<Animator>().runtimeAnimatorController = (RuntimeAnimatorController)RuntimeAnimatorController.Instantiate(GetEnemySprite(enemyLines[y]));
            }
        }
    }

    // visual
    private int[] enemyLines;

    void Start()
    {
        enemyLines = new int[lineSize];
        for (int i = 0; i < lineSize; i++)
        {
            // escolhe sprite aleatória
            enemyLines[i] = Random.Range(0, 10);
        }
        InstantiateEnemies();
    }

    void Update()
    {
    }
}
