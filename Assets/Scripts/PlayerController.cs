using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 7.5f;
    public float boundX = 7.5f;
    public GameObject missile;

    private GameObject ownMissile;

    private Rigidbody2D rb2d;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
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
            mscript.ShootFromPlayer();
        }
    }
}
