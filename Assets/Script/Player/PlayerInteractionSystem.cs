using Unity.VisualScripting;
using UnityEngine;

public class PlayerInteractionSystem : MonoBehaviour
{

    [Header("Interaction System")]
    [SerializeField]private bool enableInteractionSystem = true;
    [SerializeField] private float interactionDistance = 100f;
    [SerializeField]private LayerMask interactionLayerMask;

    IInteractable interactable;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(enableInteractionSystem)
        {
            HandleInteraction();
            InteractionBeam();
        }
    }
    void HandleInteraction()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Ray interactionRay = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
            // Ray interactionRay = new Ray(transform.position, transform.forward);
            RaycastHit hitInfo;
            if (Physics.Raycast(interactionRay, out hitInfo, interactionDistance, interactionLayerMask))
            {
                if(hitInfo.transform.TryGetComponent<IInteractable>(out IInteractable interactable))
                {
                    interactable.Interact();
                }
            }
        }
    }
    void InteractionBeam()
    {
        Ray beforeBeamRay = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        RaycastHit hitInfo;
        if (Physics.Raycast(beforeBeamRay, out hitInfo, interactionDistance, interactionLayerMask))
        {
            Debug.DrawLine(beforeBeamRay.origin, hitInfo.point, Color.green);
            IInteractable newInteractable = hitInfo.transform.GetComponent<IInteractable>();
            if (newInteractable == null) return;
            if (interactable == newInteractable) return;
            interactable = newInteractable;
            interactable.Highlight();
        }
        else
        {
            if(interactable!= null)
            {
                interactable.UnHighlight();
                interactable = null;
            }
            Debug.DrawRay(beforeBeamRay.origin, beforeBeamRay.direction * interactionDistance, Color.red);
        }
    }
}
