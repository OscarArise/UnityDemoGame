using UnityEngine;
using UnityEngine.UI;

public class ImageController : MonoBehaviour
{
    [Header("UI")]
    public GameObject imageRoot;         // El panel completo (ImageUI)
    public Image imageDisplay;           // La imagen que se muestra

    [Header("Player control")]
    public MonoBehaviour playerController; // <-- arrastra tu PlayerController aquí

    [Header("Interaction UI")]
    public GameObject interactLabel;

    private bool imageOpen = false;

    void Start()
    {
        if (imageRoot != null) imageRoot.SetActive(false);
    }

    void Update()
    {
        if (!imageOpen) return;

        if (Input.GetKeyDown(KeyCode.Escape))
            CloseImage();
    }

    public void OpenImage(Sprite spriteOverride = null)
    {
        imageOpen = true;

        if (spriteOverride != null && imageDisplay != null)
            imageDisplay.sprite = spriteOverride;

        if (imageRoot != null) imageRoot.SetActive(true);

        // 🔒 Bloquear jugador
        if (playerController != null) playerController.enabled = false;

        Cursor.visible = true;
        if (interactLabel != null) interactLabel.SetActive(false);
    }

    public void CloseImage()
    {
        imageOpen = false;

        if (imageRoot != null) imageRoot.SetActive(false);

        // 🔓 Reactivar jugador
        if (playerController != null) playerController.enabled = true;

        Cursor.visible = false;
        if (interactLabel != null) interactLabel.SetActive(true);
    }
}
