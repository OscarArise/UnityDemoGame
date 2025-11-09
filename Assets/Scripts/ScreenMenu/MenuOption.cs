using UnityEngine;

public class MenuOption : MonoBehaviour
{
    public string optionName = "Opción";

    private void OnMouseDown()
    {
        Debug.Log("Seleccionaste: " + optionName);

        if (optionName == "Cerrar Menú")
        {
            // Cierra el menú al hacer clic en esta opción
            transform.parent.gameObject.SetActive(false);
            Time.timeScale = 1f; // reanuda el juego
        }

        if (optionName == "Iniciar Misión")
        {
            // Aquí pones la lógica de iniciar misión
            Debug.Log("¡Misión iniciada!");
        }
    }
}
