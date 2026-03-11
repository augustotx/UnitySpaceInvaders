using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class GameManager : MonoBehaviour
{
    [Header("Logic")]
    public int lineSize = 5;
    public GameObject enemyObj;
    public GameObject playerObj;
    public Vector2 upperLeftPos;
    public Vector2 gridSize;
    public int lifeCount;
    public int points = 0;
    private bool has_died = false;
    public bool has_won = false;
    public Transform canvas;

    // enemy instances
    public List<GameObject> enemyList = new List<GameObject>();

    [Header("Sprites")]
    public RuntimeAnimatorController[] enemies;

    [Header("UI")]
    public TextMeshProUGUI lifeText;

    // missile/spawn settings
    [Header("Missiles")]
    public GameObject missilePrefab;         // assign missile prefab in Inspector
    public float missileTimer = 0f;
    public float missileWaitTime = 3.0f;     // initial delay between enemy shots
    public float missileSpeed = 2.0f;        // initial missile speed (positive value -> we'll send downward)

    [Header("Saucer")]
    public GameObject saucerObj;
    public float saucerTimer = 0f;
    public float saucerWaitTime = 30f;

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
                var anim = e.GetComponent<Animator>();
                if (anim != null)
                    anim.runtimeAnimatorController = (RuntimeAnimatorController)RuntimeAnimatorController.Instantiate(GetEnemySprite(enemyLines[y]));
                enemyList.Add(e);
                var es = e.GetComponent<EnemyScript>();
                es.type = enemyLines[y];
            }
        }
    }

    void ResetSaucerWaitime()
    {
        saucerWaitTime = Random.Range(30f,50f);
    }

    // visual
    private int[] enemyLines;

    void Start()
    {
        ResetSaucerWaitime();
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
        saucerTimer += Time.deltaTime;
        if (lifeCount <= 0 && !has_died)
        {
            has_died = true;
            playerObj.GetComponent<Player>().Die();
            Defeat();
        }
        lifeText.text = $"Vidas: {lifeCount}";
        HandleEnemyListCleanup();
        HandleMissileSpawning();
        if (enemyList.Count == 0 && !has_won) Victory();
        if (saucerTimer >= saucerWaitTime)
        {
            Instantiate(saucerObj);
            ResetSaucerWaitime();
            saucerTimer = 0f;
        }
    }

    // remove destroyed/null entries so random selection is safe
    private void HandleEnemyListCleanup()
    {
        enemyList.RemoveAll(e => e == null);
    }

    private void HandleMissileSpawning()
    {
        // same decreasing-timer logic as the enemy script
        missileTimer += Time.deltaTime;
        if (missileTimer >= missileWaitTime)
        {
            SpawnMissileFromRandomEnemy();

            // reset timer and make spawning slightly faster and missiles slightly faster
            missileTimer = 0f;
            missileWaitTime *= 0.99f;
            missileSpeed *= 1f + (1f - 0.99f);
        }
    }

    private void SpawnMissileFromRandomEnemy()
    {
        if (missilePrefab == null)
        {
            Debug.LogWarning("[GameManager] missilePrefab not assigned");
            return;
        }

        if (enemyList.Count == 0)
        {
            // no enemies alive
            return;
        }

        // choose a random living enemy
        int idx = Random.Range(0, enemyList.Count);
        GameObject enemy = enemyList[idx];
        if (enemy == null) return;

        // instantiate missile at enemy position
        GameObject missile = Instantiate(missilePrefab, enemy.transform.position, Quaternion.identity);

        // optional: name it for clarity
        missile.name = "Enemy Missile";

        // try to set velocity directly (works even if missile's Start ran already)
        var rb = missile.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            // send it downward; use linearVelocity if your Unity version uses it
            var vel = rb.linearVelocity;
            vel.y = -Mathf.Abs(missileSpeed);
            rb.linearVelocity = vel;
        }
        else
        {
            Debug.LogWarning("[GameManager] missile prefab missing Rigidbody2D");
        }

        var mc = missile.GetComponent<MissileController>();
        if (mc != null)
        {
            // pass the speed you want the enemy missile to have (negative to go down if your convention is that)
            mc.InitializeAsEnemyShot(-Mathf.Abs(missileSpeed));
        }
    }

    public RawImage victoryImg;
    public RawImage defeatImg;
    public GameObject earthBoom;

    void Victory()
    {
        has_won = true;
        var v = Instantiate(victoryImg);
        v.transform.SetParent(canvas, false);
    }

    void Defeat()
    {
        var d = Instantiate(defeatImg);
        d.transform.SetParent(canvas, false);

        var e = Instantiate(earthBoom);
    }
}