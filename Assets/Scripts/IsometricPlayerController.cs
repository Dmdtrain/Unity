using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Animator))]
public class IsometricPlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("Movement speed in units per second.")]
    public float moveSpeed = 5f;
    
    [Tooltip("How fast the character rotates towards the movement direction.")]
    public float turnSpeed = 15f;

    [Header("Animation Settings")]
    [Tooltip("If true, pauses the animator when the character is not moving.")]
    public bool pauseAnimationWhenIdle = true;

    private CharacterController characterController;
    private Animator animator;
    private Camera mainCamera;

    private void Start()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        mainCamera = Camera.main;

        // Force character controller to align with ground on start
        if (characterController.isGrounded)
        {
            characterController.Move(Vector3.down * 0.1f);
        }
    }

    private void Update()
    {
        // Get keyboard movement input using the New Input System
        Vector2 input = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) input.y += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) input.y -= 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) input.x -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) input.x += 1f;
        }

        Vector3 moveDirection = Vector3.zero;

        if (input.sqrMagnitude > 0.001f)
        {
            input.Normalize();

            // Calculate movement direction relative to the camera
            if (mainCamera != null)
            {
                Vector3 camForward = Vector3.ProjectOnPlane(mainCamera.transform.forward, Vector3.up).normalized;
                Vector3 camRight = Vector3.ProjectOnPlane(mainCamera.transform.right, Vector3.up).normalized;
                moveDirection = camForward * input.y + camRight * input.x;
            }
            else
            {
                // Fallback to absolute directions if no camera is found
                moveDirection = new Vector3(input.x, 0f, input.y);
            }
        }

        // Apply gravity
        Vector3 velocity = moveDirection * moveSpeed;
        if (!characterController.isGrounded)
        {
            velocity.y = Physics.gravity.y;
        }
        else
        {
            velocity.y = -0.5f; // Small downward force to stay grounded
        }

        // Move the character
        characterController.Move(velocity * Time.deltaTime);

        // Rotate character towards movement direction
        if (moveDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);

            if (pauseAnimationWhenIdle)
            {
                animator.speed = 1f;
            }
        }
        else
        {
            if (pauseAnimationWhenIdle)
            {
                animator.speed = 0f; // Pause walking cycle when not moving
            }
        }
    }
}
