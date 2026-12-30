using UnityEngine;
using Unity.Netcode;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class PlayerMovement : NetworkBehaviour
{
    // liikkumisnopeus
    [Header("Movement")]
    public float moveSpeed = 5f;

    // hyppyvoima ja tˆrm‰ys maan kanssa
    [Header("Jump")]
    public float jumpForce = 7f;
    public float groundCheckDistance = 0.15f;
    public LayerMask groundLayer = ~0;

    // pelaajan tiedot ja fysiikka
    private PlayerHealth playerHealth;
    private Rigidbody rb;
    private CapsuleCollider capsule;

    private float horizontal;
    private float vertical;
    private bool jumpRequested;

    void Start()
    {
        playerHealth = GetComponent<PlayerHealth>();
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();

        // Painovoima p‰‰lle
        rb.useGravity = true;
        rb.isKinematic = false;

        // Estet‰‰n pelaajan kaatuminen
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void Update()
    {
        if (!IsOwner || playerHealth == null)
            return;

        // Ei liikett‰ kuolleena tai pelin p‰‰tytty‰
        if (playerHealth.currentHealth.Value <= 0 ||
            playerHealth.gameOver.Value)
        {
            horizontal = 0f;
            vertical = 0f;
            jumpRequested = false;
            return;
        }

        // WASD
        horizontal = Input.GetAxis("Horizontal");
        vertical = Input.GetAxis("Vertical");

        // Hyppy v‰lilyˆnnill‰
        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpRequested = true;
        }
    }

    void FixedUpdate()
    {
        if (!IsOwner || playerHealth == null)
            return;

        if (playerHealth.currentHealth.Value <= 0 ||
            playerHealth.gameOver.Value)
        {
            horizontal = 0f;
            vertical = 0f;
            jumpRequested = false;
            return;
        }

        // Liikesuunta pelaajan katseen mukaan
        Vector3 movement =
            transform.right * horizontal +
            transform.forward * vertical;

        movement.y = 0f;
        movement = Vector3.ClampMagnitude(movement, 1f);

        // S‰ilytet‰‰n pystysuuntainen nopeus, Copilotilla luotu koodi
        #if UNITY_6000_0_OR_NEWER
            Vector3 velocity = rb.linearVelocity;
        #else
            Vector3 velocity = rb.velocity;
        #endif

        velocity.x = movement.x * moveSpeed;
        velocity.z = movement.z * moveSpeed;

        #if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = velocity;
        #else
            rb.velocity = velocity;
        #endif

        // Hyppy vain maassa
        if (jumpRequested && IsGrounded())
        {
            rb.AddForce(
                Vector3.up * jumpForce,
                ForceMode.VelocityChange
            );
        }

        jumpRequested = false;
    }

    
    bool IsGrounded()
    {
        Bounds bounds = capsule.bounds;

        Vector3 origin = bounds.center;

        float rayLength =
            bounds.extents.y + groundCheckDistance;

        return Physics.Raycast(
            origin,
            Vector3.down,
            rayLength,
            groundLayer,
            QueryTriggerInteraction.Ignore
        );
    }
}