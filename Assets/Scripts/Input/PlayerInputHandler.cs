using System;
using UnityEngine;

public class PlayerInputHandler : MonoBehaviour
{
    private PlayerInputActions inputActions;

    public event Action Pressed;

    private void Awake()
    {
        inputActions = new PlayerInputActions();

        inputActions.Player.Press.started += ctx => Pressed?.Invoke();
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
