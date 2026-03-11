using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BossScript : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 4.0f;
    public float leftSpawnX = -10f;
    public float rightDespawnX = 10f;
    public float targetY = 4f;

    private Rigidbody2D rb2d;
    public Sprite deathSprite;
    public float deathDelay = 1f;
    void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        // place boss at far left
        transform.position = new Vector3(leftSpawnX, targetY, 0);

        rb2d.gravityScale = 0f;
        rb2d.bodyType = RigidbodyType2D.Dynamic;

        // move to the right
        var vel = rb2d.linearVelocity;
        vel.x = speed;
        vel.y = 0;
        rb2d.linearVelocity = vel;
    }

    void Update()
    {
        // keep rotation fixed
        transform.rotation = Quaternion.identity;

        // despawn when reaching right side
        if (transform.position.x > rightDespawnX)
        {
            Destroy(gameObject);
        }
    }

    public void Die()
    {
        StartCoroutine(DieRoutine());
    }

    private IEnumerator DieRoutine()
    {
        var sr = GetComponent<SpriteRenderer>();
        // stop movement
        if (rb2d != null)
        {
            rb2d.linearVelocity = Vector2.zero;
            rb2d.simulated = false;
        }

        // change sprite
        if (sr != null && deathSprite != null)
        {
            sr.sprite = deathSprite;
        }

        yield return new WaitForSeconds(deathDelay);

        Destroy(gameObject);
    }
}