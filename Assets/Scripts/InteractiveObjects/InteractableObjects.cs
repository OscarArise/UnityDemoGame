using UnityEngine;

public class Interactable : MonoBehaviour
{
    [Header("Identificador del objeto (etapa)")]
    public string objetoNombre; // Ej: "Book", "Poster", "Laptop"

    [Header("Mensaje en consola")]
    public string interactionMessage = "Presiona E para interactuar";

    [Header("Controladores de UI/Animación")]
    public MenuController menuController; 
    public BookController bookController; 
    public ImageController imageController; 
    public AnimationController animationController; 

    [Header("Distancia de interacción")]
    public float interactionRadius = 1.5f;

    [Header("Layer del Player")]
    public LayerMask playerLayer;

    private bool playerInRange = false;

    void Update()
    {
        // Verifica si el Player está dentro del rango
        Collider2D hit = Physics2D.OverlapCircle(transform.position, interactionRadius, playerLayer);
        playerInRange = hit != null;

        // Si el player está en rango y presiona E, abrir/cerrar
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            bool interacted = false; // 👈 Aquí estaba faltando

            if (menuController != null)
            {
                interacted = true;
                if (menuController.menuRoot.activeSelf)
                    menuController.CloseMenu();
                else
                    menuController.OpenMenu();
            }
            else if (bookController != null)
            {
                interacted = true;
                if (bookController.bookRoot.activeSelf)
                    bookController.CloseBook();
                else
                    bookController.OpenBook();
            }
            else if (imageController != null)
            {
                interacted = true;
                if (imageController.imageRoot.activeSelf)
                    imageController.CloseImage();
                else
                    imageController.OpenImage();
            }
            else if (animationController != null)
            {
                interacted = true;
                if (animationController.animationRoot.activeSelf)
                    animationController.CloseAnimation();
                else
                    animationController.OpenAnimation();
            }
            else
            {
                Debug.LogWarning("No hay controlador asignado en " + gameObject.name);
            }

            // 👇 Solo si realmente interactuó con algo
            if (interacted && !string.IsNullOrEmpty(objetoNombre))
            {
                GameManager gm = FindObjectOfType<GameManager>();
                if (gm != null)
                {
                    gm.InteractuarCon(objetoNombre);
                }
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}
