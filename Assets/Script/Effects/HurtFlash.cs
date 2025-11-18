using System.Collections;
using UnityEngine;
using UnityEngine.UI;
public class HurtFlash : MonoBehaviour
{
    [Header("Flash Settings")]
    [SerializeField] private Image flashPanel;
    [SerializeField] private bool flashEnabled = true;
    [SerializeField] private float flashDuration = 0.3f;
    [SerializeField] private Color flashColor = Color.red;
    [SerializeField] private float initialFlashAlpha = 0.4f;
    [SerializeField]private float finalFlashAlpha = 0.1f;

    private float flashTimer = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (flashEnabled) flashPanel.enabled = true;
        else flashPanel.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnFlash()
    {
        flashEnabled = true;
        flashPanel.enabled = true;
        StartCoroutine(Fade(initialFlashAlpha,finalFlashAlpha));
        Debug.Log("Hurting");
    }
    public void OnDie()
    {
        StartCoroutine(Fade(initialFlashAlpha,1f));
    }
    IEnumerator Fade(float initialFlashAlpha,float finalFlashAlpha)
    {
        float elapsedTime = 0f;
       
        while(elapsedTime < flashDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(initialFlashAlpha, finalFlashAlpha, elapsedTime / flashDuration);
            flashPanel.color = new Color(flashColor.r, flashColor.g, flashColor.b, alpha);
            yield return null;
        }
    }

   public void OffFlash()
    {
        flashEnabled = false;
        ResetFlash();
        DisableFlashPanel();
    }
    void ResetFlash()
    {
        flashTimer = 0f;
    }
    void DisableFlashPanel()
    {
        flashPanel.enabled = false;
    }
}
