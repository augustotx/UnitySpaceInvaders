using UnityEngine;

public class MissileController : MonoBehaviour
{
    private bool is_from_player = false;
    public float speed = -2.0f;
    public float boundY = 10f;
    private Rigidbody2D rb2d;
    private GameManager gameManager;
    void OnCollisionEnter2D(Collision2D coll)
    {
        Vector2 vel = Vector2.zero;
        if (coll.collider.CompareTag("Player"))
        {
            if (is_from_player)
            {
                // perde vida
            }
            return;
        }
        else if (coll.collider.CompareTag("Enemy"))
        {
            if (!is_from_player)
            {
                // mata inimigo
            }
            return;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject camera = GameObject.Find("Main Camera");
        gameManager = camera.GetComponent<GameManager>();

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
        is_from_player = true;
        speed *= -1;
        var vel = rb2d.linearVelocity;
        vel.y = speed;
        rb2d.linearVelocity = vel;
    }
}
