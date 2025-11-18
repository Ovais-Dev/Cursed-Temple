using UnityEngine;
using TMPro;
public class InteractionManger : MonoBehaviour
{
    public static InteractionManger Instance;

    [Header("Interaction Panel")]
    [SerializeField] private GameObject intaractablePanel;
    [SerializeField] private TextMeshProUGUI interactionMessageText;

    string interactableMessage;
   bool interactionEnabled = false;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }
    private void Start()
    {
        HideInteractionPanel();
    }
    public void ShowInteractionPanel(string message)
    {
        if(interactableMessage == message && interactionEnabled)
            return;
        interactionEnabled = true;
        intaractablePanel.SetActive(true);
        interactableMessage = message;
        interactionMessageText.text = message;
    }
    public void HideInteractionPanel()
    {
        interactionEnabled = false;

        intaractablePanel.SetActive(false);
        interactableMessage = string.Empty;
    }
}
