using UnityEngine;

public class Collectibles : MonoBehaviour,IInteractable
{

    [SerializeField] private string message = "Press E to collect";
    public void Interact()
    {
        Debug.Log("Collected " + gameObject.name);
        //do other stuffs
    }
    public void Highlight()
    {
        // Implement highlight logic here (e.g., change material color)
        InteractionManger.Instance.ShowInteractionPanel(message);
    }
    public void UnHighlight()
    {
               // Implement unhighlight logic here (e.g., revert material color)
        InteractionManger.Instance.HideInteractionPanel();
    }

    
}
