using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    private Rigidbody2D rb2d;
    public float timer = 1.0f;
    public GameObject missile;
    public float waitTime = 1.0f;
    public float speed = 2.0f;

    [Header("Gfx")]
    public Animator animator;

    [Header("Logic")]
    public GameManager gameManager;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject camera = GameObject.Find("Main Camera");
        gameManager = camera.GetComponent<GameManager>();

        rb2d = GetComponent<Rigidbody2D>();
        var vel = rb2d.linearVelocity;
        vel.x = speed;
        rb2d.linearVelocity = vel;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= waitTime)
        {
            ChangeState();
            timer = 0.0f;
        }
        speed += Time.deltaTime / 50;
        waitTime -= Time.deltaTime /50;
        var vel = rb2d.linearVelocity;
        if (vel.x < 0)
        {
            vel.x = speed * (-1);
        }
        else
        {
            vel.x = speed;
        }

        rb2d.linearVelocity = vel;
    }

    void ChangeState()
    {
        var vel = rb2d.linearVelocity;
        vel.x *= -1;
        rb2d.linearVelocity = vel;
    }

}
