using System.Collections;
using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    private Rigidbody2D rb2d;
    private Collider2D col2d;
    private SpriteRenderer sr;

    public float timer = 1.0f;
    public float waitTime = 1.0f;
    public float speed = 2.0f;

    public int type;

    [Header("Gfx")]
    public Animator animator;
    public Sprite deathSprite; // assign this in the Inspector

    // internal state
    private bool dying = false;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        col2d = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();

        if (rb2d != null)
        {
            var vel = rb2d.linearVelocity;
            vel.x = speed;
            rb2d.linearVelocity = vel;
        }
        else
        {
            Debug.LogWarning("[EnemyScript] Rigidbody2D missing on " + gameObject.name);
        }
    }

    void Update()
    {
        if (dying) return; // don't run movement while dying

        timer += Time.deltaTime;
        if (timer >= waitTime)
        {
            ChangeState();
            timer = 0.0f;
            waitTime *= 0.99f;
            speed *= 1f + (1f - 0.99f);
        }

        if (rb2d != null)
        {
            var vel = rb2d.linearVelocity;
            vel.x = (vel.x < 0) ? -speed : speed;
            rb2d.linearVelocity = vel;
        }
    }

    void ChangeState()
    {
        if (rb2d == null) return;
        var vel = rb2d.linearVelocity;
        vel.x *= -1;
        rb2d.linearVelocity = vel;
    }

    public void Die()
    {
        if (dying) return;
        StartCoroutine(DieRoutine());
    }

    private IEnumerator DieRoutine()
    {
        dying = true;

        // stop animator if present
        if (animator != null) animator.enabled = false;

        // switch sprite if we have a sprite renderer and a death sprite
        if (sr != null)
        {
            if (deathSprite != null)
                sr.sprite = deathSprite;
            else
                Debug.LogWarning("[EnemyScript] deathSprite not assigned on " + gameObject.name);
        }
        else
        {
            Debug.LogWarning("[EnemyScript] SpriteRenderer missing on " + gameObject.name);
        }

        // disable collider so it won't be hit again
        if (col2d != null) col2d.enabled = false;

        // stop physics / movement
        if (rb2d != null)
        {
            rb2d.linearVelocity = Vector2.zero;
            rb2d.simulated = false;
        }

        // wait 5 seconds before destroying
        yield return new WaitForSeconds(1f);

        Destroy(gameObject);
    }
}