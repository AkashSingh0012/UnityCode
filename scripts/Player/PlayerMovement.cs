using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
    
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private CharacterController characterController;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float CrouchHeight = 0.7f;
   




    private Vector2 movementInput;
    private CharacterMovement playerInput;
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction walkAction;
    private InputAction sprintAction;
    private InputAction crouchAction;
    private float jumpvelocity;

    void Awake()
    {
        
        playerInput = new CharacterMovement();
        characterController = GetComponent<CharacterController>();

    }
    void OnEnable()
    {
        playerInput.Enable();

        moveAction = playerInput.Player.Move;
        moveAction.Enable();
        
        jumpAction = playerInput.Player.Jump;
        jumpAction.Enable();



        crouchAction = playerInput.Player.Crouch;
        crouchAction.Enable();
        
        walkAction = playerInput.Player.Walk;
        walkAction.Enable();
        
        sprintAction = playerInput.Player.Sprint;
        sprintAction.Enable();
        sprintAction.performed += Sprint;
        sprintAction.canceled += Sprint;
        
        walkAction.performed += Walk;
        walkAction.canceled += Walk;
        
        jumpAction.performed += Jump;
        
        crouchAction.performed += Crouch;
        crouchAction.canceled += Crouch;

        
    }
    void OnDisable()
    {
        playerInput.Disable();
        
        moveAction.Disable();

        jumpAction.Disable();
        
        crouchAction.Disable();
        
        walkAction.Disable();
        
        sprintAction.Disable();

        jumpAction.performed -= Jump;
        
        crouchAction.performed -= Crouch;
        crouchAction.canceled -= Crouch;
        
        walkAction.performed -= Walk;
        walkAction.canceled -= Walk;
        
        sprintAction.performed -= Sprint;
        sprintAction.canceled -= Sprint;
    }
    void Update()
    {
        
        HandleMovement();
        ApplyGravity();
    }

    void HandleMovement()
    {
        
        movementInput = moveAction.ReadValue<Vector2>();
        Vector3 move = transform.right * movementInput.x + transform.forward * movementInput.y;
        characterController.Move(move * speed * Time.deltaTime);
    }
    void Jump(InputAction.CallbackContext context)
    {
        if (characterController.isGrounded)
        {
            jumpvelocity = jumpForce;
        }
    }
    void ApplyGravity()
    {
        if (characterController.isGrounded && jumpvelocity < 0)
    {
        jumpvelocity = -2f; 
    }

    jumpvelocity += gravity * Time.deltaTime;

    Vector3 gravityMove = new Vector3(0, jumpvelocity, 0);
    characterController.Move(gravityMove * Time.deltaTime);
    }
    void Crouch(InputAction.CallbackContext context)
    {
        
        if (context.performed)
        {

            Debug.Log("Crouch");
            

        }
        else if (context.canceled)
        {
            Debug.Log("UnCrouch");
        }
    }
    void Walk(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            speed = 2f;
        }
        else if (context.canceled)
        {
            speed = 5f;
        }
    }
    void Sprint(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            speed = 8f;
        }
        else if (context.canceled)
        {
            speed = 5f;
        }
    }
}
