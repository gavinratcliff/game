using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveForce = 10f;
    public float maxSpeed = 8f;

    private Rigidbody rb;
    private Vector2 moveInput;

    private enum CarryingState {
        Nothing,
        Seeds,
    };

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) 
        {
            Debug.LogError("No rigidbody found on " + gameObject.name);
        }


    }

    // Update is called once per frame
    void Update()
    {
    }

    void FixedUpdate() 
    {
        // Read keyboard input directly using the new Input System
        Vector2 moveInput = Vector2.zero;
        
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            // Read WASD or Arrow keys
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
                moveInput.y += 1;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
                moveInput.y -= 1;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                moveInput.x -= 1;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                moveInput.x += 1;
                
            // Normalize diagonal movement
            moveInput = moveInput.normalized;
        }
        
        // Read gamepad input if available
        var gamepad = Gamepad.current;
        if (gamepad != null)
        {
            Vector2 gamepadInput = gamepad.leftStick.ReadValue();
            if (gamepadInput.magnitude > moveInput.magnitude)
                moveInput = gamepadInput;
        }
        
        // Apply movement
        Vector3 movement = new Vector3(moveInput.x, 0.0f, moveInput.y);
        
        if (movement.magnitude > 0.1f)
        {
            if (rb.linearVelocity.magnitude < maxSpeed) 
            {
                rb.AddForce(movement * moveForce);
            }
        }
    }
}
