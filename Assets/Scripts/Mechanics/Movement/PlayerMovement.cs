using UnityEngine;

[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float moveSpeed = 5f;

    private PlayerInputHandler playerInputHandler;

    private void Awake()
    {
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
