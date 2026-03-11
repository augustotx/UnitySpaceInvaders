using UnityEngine;
using TMPro;
public class MissileController : MonoBehaviour
{
    private bool is_from_player = false;
    public float speed = -2.0f;
    public float boundY = 10f;
    private Rigidbody2D rb2d;
    private GameManager gameManager;
    private TextMeshProUGUI pointText;
    void OnCollisionEnter2D(Collision2D coll)
    {
        if (coll.collider.CompareTag("Player"))
        {
            Debug.Log("Player Col");
            if (!is_from_player)
            {
                // perde vida
                gameManager.lifeCount -= 1;
                Destroy(this.gameObject);
            }
        }
        else if (coll.collider.CompareTag("Enemy"))
        {
            Debug.Log("Enemy Col");
            if (is_from_player)
            {
                // mata inimigo
                var es = coll.gameObject.GetComponent<EnemyScript>();
                    int pointsToScore;
                if (es != null)
                {
                    if (es.type < 3) { pointsToScore = 10; }
                    else if (es.type < 6) { pointsToScore = 20; }
                    else { pointsToScore = 30; }
                    es.Die();
                } else
                {
                    // is saucer
                    pointsToScore = 50;
                    var bs = coll.gameObject.GetComponent<BossScript>();
                    bs.Die();
                }
                gameManager.points += pointsToScore;
                pointText.text = $"Pontos: {gameManager.points}";
                Destroy(this.gameObject);
            }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject camera = GameObject.Find("Main Camera");
        gameManager = camera.GetComponent<GameManager>();

        GameObject ptxt = GameObject.Find("Points");
        pointText = ptxt.GetComponent<TextMeshProUGUI>();

        rb2d = GetComponent<Rigidbody2D>();
        var vel = rb2d.linearVelocity;
        vel.y = speed;
        rb2d.linearVelocity = vel;
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.y > boundY || transform.position.y < (boundY * -1)) Destroy(this.gameObject);
    }

    public void ShootFromPlayer()
    {
        this.gameObject.name = "Own Missile";
        rb2d = GetComponent<Rigidbody2D>();
        is_from_player = true;
        speed *= -1;
        var vel = rb2d.linearVelocity;
        vel.y = speed;
        rb2d.linearVelocity = vel;
    }

    public void InitializeAsEnemyShot(float initialSpeed)
    {
        is_from_player = false;

        // set speed and velocity
        rb2d = GetComponent<Rigidbody2D>();
        speed = initialSpeed;
        if (rb2d != null)
        {
            var vel = rb2d.linearVelocity;
            vel.y = speed;
            rb2d.linearVelocity = vel;
        }

        // ignore collisions with every currently existing enemy collider
        var myCol = GetComponent<Collider2D>();
        if (myCol == null)
        {
            Debug.LogWarning("[Missile] no Collider2D to IgnoreCollision with enemies");
            return;
        }

        var enemies = GameObject.FindGameObjectsWithTag("Enemy");
        for (int i = 0; i < enemies.Length; i++)
        {
            // ignores all colliders on that enemy (covers child colliders)
            var cols = enemies[i].GetComponentsInChildren<Collider2D>();
            foreach (var c in cols)
            {
                if (c != null)
                    Physics2D.IgnoreCollision(myCol, c, true);
            }
        }
    }
}
