using System;
using UnityEngine;

public class PlayerInputHandler : MonoBehaviour
{
    private PlayerInputActions inputActions;

    public event Action Pressed;

    public Vector2 MoveInput { get; private set; }

    private void Awake()
    {
        inputActions = new PlayerInputActions();

        inputActions.Player.Press.started += ctx => Pressed?.Invoke();

        inputActions.Player.Movement.performed += ctx => MoveInput = ctx.ReadValue<Vector2>();
        inputActions.Player.Movement.canceled += ctx => MoveInput = Vector2.zero;
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }
}
