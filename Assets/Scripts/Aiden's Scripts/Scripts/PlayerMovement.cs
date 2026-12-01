using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{

    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;
    public Transform cameraTransform;
   
    public float gravity = -9.81f;

    private CharacterController controller;
    private Vector3 velocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    private void Update()
    {
        MovePlayer();
    }
    

    private void MovePlayer()
    {
        if (Keyboard.current == null || cameraTransform == null)
            return;

        // Read movement input.
        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
            horizontal -= 1f;

        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
            horizontal += 1f;

        if (Keyboard.current.wKey.isPressed ||
            Keyboard.current.upArrowKey.isPressed)
            vertical += 1f;

        if (Keyboard.current.sKey.isPressed ||
            Keyboard.current.downArrowKey.isPressed)
            vertical -= 1f;

        Vector3 inputDirection = new Vector3(
            horizontal,
            0f,
            vertical
        ).normalized;

        // Get camera directions, ignoring camera height/pitch.
        Vector3 cameraForward = cameraTransform.forward;
        Vector3 cameraRight = cameraTransform.right;

        cameraForward.y = 0f;
        cameraRight.y = 0f;

        cameraForward.Normalize();
        cameraRight.Normalize();

        // Convert input into camera-relative movement.
        Vector3 movement =
            cameraForward * inputDirection.z +
            cameraRight * inputDirection.x;

        movement = Vector3.ClampMagnitude(movement, 1f);

        // Rotate character towards movement direction.
        if (movement.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(movement);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // Apply horizontal movement.
        controller.Move(
            movement * moveSpeed * Time.deltaTime
        );

        // Apply gravity.
        if (controller.isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);
    }
}
