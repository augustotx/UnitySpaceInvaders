using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 7.5f;
    public float boundX = 7.5f;
    public GameObject missile;

    // death visuals / behavior
    [Header("Death")]
    public Sprite deathSprite;           // assign in Inspector
    public float deathDelay = 3f;        // seconds before destroying player

    private GameObject ownMissile;
    private Rigidbody2D rb2d;
    private SpriteRenderer sr;
    private Collider2D col2d;
    private bool dying = false;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        col2d = GetComponent<Collider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (dying) return; // block input & movement while dying

        var vel = rb2d.linearVelocity;
        if (Input.GetKey(KeyCode.D))
        {
            vel.x = speed;
        }
        else if (Input.GetKey(KeyCode.A))
        {
            vel.x = -speed;
        }
        else
        {
            vel.x = 0;
        }
        rb2d.linearVelocity = vel;

        var pos = transform.position;
        if (pos.x > boundX)
        {
            pos.x = boundX;
        }
        else if (pos.x < -boundX)
        {
            pos.x = -boundX;
        }
        transform.position = pos;

        if (Input.GetKey(KeyCode.Space))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        GameObject cantfire = GameObject.Find("Own Missile");
        if (cantfire == null)
        {
            ownMissile = Instantiate(missile, new Vector3(this.transform.position.x, this.transform.position.y + 0.55f, 0f), this.transform.rotation);
            MissileController mscript = ownMissile.GetComponent<MissileController>();
            if (mscript != null) mscript.ShootFromPlayer();
        }
    }

    // public Die method so GameManager or other systems can call it
    public void Die()
    {
        if (dying) return;
        StartCoroutine(DieRoutine());
    }

    private IEnumerator DieRoutine()
    {
        dying = true;

        Debug.Log("[Player] Die called on " + gameObject.name);

        // change sprite to death sprite if provided
        if (sr != null)
        {
            if (deathSprite != null) sr.sprite = deathSprite;
            else Debug.LogWarning("[Player] deathSprite not assigned");
        }
        else
        {
            Debug.LogWarning("[Player] SpriteRenderer missing");
        }

        // disable collider so it won't get hit again
        if (col2d != null) col2d.enabled = false;

        // stop physics and movement
        if (rb2d != null)
        {
            rb2d.linearVelocity = Vector2.zero;
            rb2d.simulated = false;
        }

        // destroy any existing player missile (so it doesn't persist)
        if (ownMissile != null) Destroy(ownMissile);

        // wait before removing the player object (gives time for death visuals)
        yield return new WaitForSeconds(deathDelay);

        Destroy(gameObject);
    }
}