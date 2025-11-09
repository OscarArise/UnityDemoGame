using UnityEngine;

public class Portal : MonoBehaviour, PlayerTriggerable
{
    public void OnPlayerTriggered(PlayerController player)
    {
        // Aquí va la lógica del portal
        Debug.Log("El jugador entró en el portal");
    }
}
