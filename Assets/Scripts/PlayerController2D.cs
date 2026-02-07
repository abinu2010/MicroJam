using UnityEngine;

public class PlayerController2D : MonoBehaviour
{
    [SerializeField] private Rigidbody2D body;

    private AnimalType animalType;
    private float horizontalSpeed;
    private float verticalSpeed;
    private float jumpForce;
    private float dashImpulse;
    private float sprintMultiplier;

    private bool grounded;
    private float lastDashTime;

    private const float DashCooldown = 0.8f;

    void Reset()
    {
        body = GetComponent<Rigidbody2D>();
    }

    public void ApplyConfig(AnimalConfig config)
    {
        animalType = config.animalType;
        horizontalSpeed = config.playerHorizontalSpeed;
        verticalSpeed = config.playerVerticalSpeed;
        jumpForce = config.jumpForce;
        dashImpulse = config.dashImpulse;
        sprintMultiplier = config.sprintMultiplier;

        if (body != null)
        {
            body.gravityScale = animalType == AnimalType.Mammal ? 3f : 0f;
            body.linearVelocity = Vector2.zero;
        }

        grounded = false;
        lastDashTime = -999f;
    }

    void Update()
    {
        if (body == null) return;

        if (animalType == AnimalType.Bird)
        {
            MoveFree2D();
        }
        else if (animalType == AnimalType.Fish)
        {
            MoveFish();
        }
        else
        {
            MoveMammal();
        }
    }

    void MoveFree2D()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        body.linearVelocity = new Vector2(x * horizontalSpeed, y * verticalSpeed);
    }

    void MoveFish()
    {
        float y = Input.GetAxisRaw("Vertical");
        float x = Input.GetAxisRaw("Horizontal");

        body.linearVelocity = new Vector2(x * horizontalSpeed, y * verticalSpeed);

        if (Input.GetKeyDown(KeyCode.Space) && Time.time - lastDashTime >= DashCooldown)
        {
            body.linearVelocity += Vector2.right * dashImpulse;
            lastDashTime = Time.time;
        }
    }

    void MoveMammal()
    {
        float x = Input.GetAxisRaw("Horizontal");
        bool sprint = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        float speed = sprint ? horizontalSpeed * sprintMultiplier : horizontalSpeed;

        Vector2 v = body.linearVelocity;
        v.x = x * speed;
        body.linearVelocity = v;

        if (Input.GetKeyDown(KeyCode.Space) && grounded)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
            grounded = false;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (animalType != AnimalType.Mammal) return;

        for (int i = 0; i < collision.contactCount; i++)
        {
            var normal = collision.GetContact(i).normal;
            if (normal.y > 0.6f)
            {
                grounded = true;
                break;
            }
        }
    }
}
