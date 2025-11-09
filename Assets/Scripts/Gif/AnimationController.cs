using UnityEngine;

public class AnimationController : MonoBehaviour
{
    [Header("UI")]
    public GameObject animationRoot;       // AnimationUI (Canvas)
    public Animator animatedImageAnimator; // Animator del AnimatedImage

    [Header("Player control")]
    public MonoBehaviour playerController; // Tu PlayerController

    [Header("Interaction UI")]
    public GameObject interactLabel;       // HUD "Presiona E"

    private bool animationOpen = false;

    void Start()
    {
        if (animationRoot != null) animationRoot.SetActive(false);
    }

    void Update()
    {
        if (!animationOpen) return;

        if (Input.GetKeyDown(KeyCode.Escape))
            CloseAnimation();
    }

    public void OpenAnimation()
    {
        animationOpen = true;

        if (animationRoot != null) animationRoot.SetActive(true);

        // Reiniciar animación al frame 0 (asegúrate que el estado se llame "GifLoop")
        if (animatedImageAnimator != null)
            animatedImageAnimator.Play("GifLoop", -1, 0f);

        if (playerController != null) playerController.enabled = false;

        Cursor.visible = true;
        if (interactLabel != null) interactLabel.SetActive(false);
    }

    public void CloseAnimation()
    {
        animationOpen = false;

        if (animationRoot != null) animationRoot.SetActive(false);

        if (playerController != null) playerController.enabled = true;

        Cursor.visible = false;
        if (interactLabel != null) interactLabel.SetActive(true);
    }
}
