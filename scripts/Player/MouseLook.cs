using UnityEngine;
using UnityEngine.InputSystem;
public class MouseLook : MonoBehaviour
{
    [SerializeField] private float mouseSensitivity = 100f;

    [SerializeField] private Transform PlayerManager;
    [SerializeField] private Transform PlayerCamera;
    private CharacterMovement playerMouseLook;


    private float xRotation;



    void Awake()
    {
        playerMouseLook =    new CharacterMovement();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void OnEnable()
    {
        playerMouseLook.Enable();
        

    }
    void OnDisable()
    {
        playerMouseLook.Disable();
        
    }
    void Look(Vector2 look)
    {
        
        float mouseX = look.x * mouseSensitivity ;
        float mouseY = look.y * mouseSensitivity ;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        PlayerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        PlayerManager.Rotate(Vector3.up * mouseX);
    }
    void Update()
    {
        Look(playerMouseLook.Player.Look.ReadValue<Vector2>());
    }
}
