using UnityEngine;

public class Ball : MonoBehaviour
{
    public float speed = 7.0f;

    public KeyCode startAgaing;

    public GameObject text;

    // angle maxim respecte la vertical quan surt de la pala
    public float maxBounceAngle = 60f;
    // quant influeix el moviment de la pala en el rebot (graus)
    public float paddleInfluence = 15f;
    // component vertical minima per evitar trajectories quasi horitzontals
    public float minVertical = 0.3f;

    private Rigidbody2D rb;
    private GameManager gm;

    private bool waiting = true;
    private bool moving = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    void Start()
    {
        gm = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
    }

    void Update()
    {
        if (waiting && gm.CanLaunch())
        {
            if (Input.GetKeyDown(startAgaing))
            {
                // surt cap avall amb una petita inclinacio
                float angle = Random.Range(10f, 25f);
                if (Random.value < 0.5f)
                {
                    angle = -angle;
                }
                Vector2 dir = Quaternion.Euler(0, 0, angle) * Vector2.down;
                Launch(dir);
            }
        }
    }

    private void FixedUpdate()
    {
        if (!moving)
        {
            return;
        }

        // velocitat sempre constant i mai massa horitzontal
        Vector2 v = rb.linearVelocity;
        if (v.sqrMagnitude < 0.01f)
        {
            v = Vector2.down;
        }
        v = v.normalized;

        if (Mathf.Abs(v.y) < minVertical)
        {
            float signY = v.y >= 0 ? 1 : -1;
            float signX = v.x >= 0 ? 1 : -1;
            v.y = signY * minVertical;
            v.x = signX * Mathf.Sqrt(1 - minVertical * minVertical);
        }

        rb.linearVelocity = v * speed;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (!moving)
        {
            return;
        }

        Player player = other.gameObject.GetComponent<Player>();
        if (player != null)
        {
            BounceOnPaddle(player);
            SoundManager.Play("paddle");
        }
        else if (other.gameObject.GetComponent<Brick>() == null)
        {
            SoundManager.Play("bounce");
        }
    }

    private void BounceOnPaddle(Player player)
    {
        Vector2 v = rb.linearVelocity;

        // angle respecte la vertical (positiu = cap a la dreta)
        float angle = Mathf.Atan2(v.x, Mathf.Abs(v.y)) * Mathf.Rad2Deg;

        // si la pala es mou, la pilota agafa una mica la seva direccio
        angle += player.GetDirection() * paddleInfluence;
        angle = Mathf.Clamp(angle, -maxBounceAngle, maxBounceAngle);

        float rad = angle * Mathf.Deg2Rad;
        Vector2 dir = new Vector2(Mathf.Sin(rad), Mathf.Cos(rad));
        rb.linearVelocity = dir * speed;
    }

    public void Launch(Vector2 dir)
    {
        if (text != null)
        {
            text.SetActive(false);
        }
        waiting = false;
        moving = true;
        rb.linearVelocity = dir.normalized * speed;
    }

    public void reset(Vector3 position)
    {
        if (text != null)
        {
            text.SetActive(true);
        }
        transform.position = position;
        rb.linearVelocity = Vector2.zero;
        waiting = true;
        moving = false;
    }

    public void Stop()
    {
        rb.linearVelocity = Vector2.zero;
        waiting = false;
        moving = false;
    }

    public bool IsMoving()
    {
        return moving;
    }

    public Vector2 GetVelocity()
    {
        return rb.linearVelocity;
    }
}
