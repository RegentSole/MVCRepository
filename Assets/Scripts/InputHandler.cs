using UnityEngine;
using System;

public class InputHandler : MonoBehaviour
{
    public event Action<Vector2> OnMovementInput;

    private void Update()
    {
        HandleMovementInput();
    }

    private void HandleMovementInput()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector2 input = new Vector2(horizontal, vertical).normalized;

        if (input.magnitude > 0)
        {
            OnMovementInput?.Invoke(input);
        }
        else
        {
            OnMovementInput?.Invoke(Vector2.zero);
        }
    }
}