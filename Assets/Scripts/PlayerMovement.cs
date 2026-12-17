using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField]
    private float speed = 4f;
    [SerializeField]
    private float turnSpeed = 720f;
    [SerializeField]
    private float gravity = -20f;
    [SerializeField]
    private Transform cameraTransform;
    [SerializeField]
    private float jumpHeight = 1f;
    private Vector3 velocity;
    private CharacterController controller;
    private InputAction moveAction;
    private float verticalVelocity;

    private bool isGrounded;
    private InputSystem_Actions actions;
    public bool puedeMoverse = true;
    private Animator animator;

    private int speedHash = Animator.StringToHash("Speed");

    private void OnEnable()
    {
        actions.Enable();
    }

    private void OnDisable()
    {
        actions.Disable();
    }

    private void Awake()
    {
        actions = new InputSystem_Actions();
        actions.Player.Jump.performed += OnJump;
        controller = GetComponent<CharacterController>();

        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
        }

        moveAction = InputSystem.actions.FindAction("Move");
        
        animator = GetComponentInChildren<Animator>();
        
    }

    private void Update()
    {

        if (!puedeMoverse)
        {
            verticalVelocity = 0f;
            animator.SetFloat(speedHash, 0f);
            return;
        }
        isGrounded = controller.isGrounded;
        Vector2 input = actions.Player.Move.ReadValue<Vector2>();
        Vector3 camForward = cameraTransform.forward;
        camForward.y = 0f;
        camForward.Normalize();
        Vector3 camRight = cameraTransform.right;
        camRight.y = 0f;
        camRight.Normalize();
        Vector3 move = Vector3.ClampMagnitude(camForward * input.y + camRight * input.x, 1f);

        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = move * speed + Vector3.up * verticalVelocity;

        animator.SetFloat(speedHash, (move * speed).magnitude, 0.1f, Time.deltaTime);
        controller.Move(velocity * Time.deltaTime);

        if (move.sqrMagnitude > 0.001f)
        {
            Quaternion look = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, look, turnSpeed * Time.deltaTime);
        }
    }
    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

}
