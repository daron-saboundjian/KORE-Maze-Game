using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f; // movement speed
    public Rigidbody2D rb; // our physics 

    private InputAction moveAction; // reads player input
    private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        moveAction = GetComponent<PlayerInput>().actions["Move"];
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    // FixedUpdate ignores fps
    void FixedUpdate()
    {
        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        rb.linearVelocity = moveInput * moveSpeed;

        bool isMoving = moveInput.magnitude > 0.1f;
        animator.SetBool("isMoving", isMoving);
    }
}