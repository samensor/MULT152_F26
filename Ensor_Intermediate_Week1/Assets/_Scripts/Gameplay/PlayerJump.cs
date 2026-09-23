using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerJump : MonoBehaviour
{
    [Header("Jump Settings")]
    public float jumpForce = 8f;

    [Header("Input")]
    public InputActionReference jumpAction;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundDistance = 0.25f;
    public LayerMask groundLayer;

    [Header("Weight Settings")]
    public PlayerGrab playerGrab;

    private Rigidbody rb;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundLayer);

        if (jumpAction.action.triggered && isGrounded)
        {
            Jump();
        }
    }

    void Jump()
    {
        float finalJumpForce = jumpForce;

        if (playerGrab.carriedweight > 0)
        {
            finalJumpForce -= playerGrab.carriedweight * 0.1f;
        }

        finalJumpForce = Mathf.Max(finalJumpForce, 2f);
        rb.AddForce(Vector3.up * finalJumpForce, ForceMode.Impulse);
    }
}
