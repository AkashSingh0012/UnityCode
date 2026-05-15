using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private float interactionRange = 3f;
    [SerializeField] private Camera playerCamera;
    private CharacterMovement playerInteraction;
    private InputAction interactAction;
    [SerializeField]private LayerMask interactableLayerMask;
    
    private GameObject[] InventorySize = new GameObject[10];
    private int CurrentInventorySpace;
    void Awake()
    {
        playerInteraction = new CharacterMovement();
        CurrentInventorySpace = 0;
    }

    void OnEnable()
    {
        interactAction = playerInteraction.Player.Interact;
        interactAction.Enable();
        interactAction.performed += Interact;
    }
    void OnDisable()
    {
        playerInteraction.Disable();
        interactAction.Disable();
        interactAction.performed -= Interact;
        
    }
    
    private GameObject Isinteractable()
    {
        Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, interactionRange, interactableLayerMask))
        {
            
            Debug.Log("Interacted with: " + hit.collider.gameObject.name);
            return hit.collider.gameObject;
        }
        return null;
    }
    void Interact(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            GameObject obj = Isinteractable();
            if(obj == null) return;
            if (obj.CompareTag("Pickable"))
            {
                Pickup(obj);
            }
            else if (obj.CompareTag("Interactable"))
            {
                Debug.Log("Just interaction No pickup");
            }
        }
    }

// Picking Up the items


        bool CheckSpace()
    {
        return CurrentInventorySpace < InventorySize.Length;
    }
    void Pickup(GameObject obj)
    {
        if(CheckSpace()){
            InventorySize[CurrentInventorySpace] = obj;
            CurrentInventorySpace += 1; 
            Destroy(obj);

        }
    }

}
