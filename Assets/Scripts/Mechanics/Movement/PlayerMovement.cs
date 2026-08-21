using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D rb;
    private PlayerInputHandler playerInputHandler;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInputHandler = GetComponent<PlayerInputHandler>();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        if (playerInputHandler == null) return;

        Vector2 inputDirection = playerInputHandler.MoveInput;
        rb.linearVelocity = inputDirection * moveSpeed;
    }
}
