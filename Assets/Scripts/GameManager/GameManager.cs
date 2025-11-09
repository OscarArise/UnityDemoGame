using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text marcadorTexto;       // Lista de objetos 
    public TMP_Text etapaTexto;          // Etapa actual
    public TMP_Text ultimoObjetoTexto;   // Último objeto interactuado

    [Header("Etapas (en orden)")]
    public List<string> etapas = new List<string>() { "Book", "Image", "Animation" };

    private int etapaActual = 0; // índice (0 = Book, 1 = Poster, 2 = Laptop)
    private Dictionary<string, bool> objetosInteractuados = new Dictionary<string, bool>();

    public bool uiAbierta = false; // usado por el Player para bloquear movimiento

    void Start()
    {
        InicializarEtapas();
        ActualizarUI();
    }

    void InicializarEtapas()
    {
        objetosInteractuados.Clear();
        foreach (var e in etapas)
        {
            objetosInteractuados[e] = false;
        }
        etapaActual = 0; // siempre empezar en la primera etapa
    }

    public void InteractuarCon(string objetoNombre)
    {
        if (!objetosInteractuados.ContainsKey(objetoNombre))
            return;

        // Mostrar último objeto en UI
        if (ultimoObjetoTexto != null)
        {
            ultimoObjetoTexto.text = "Último objeto: " + objetoNombre;
        }

        // Marcar como interactuado
        objetosInteractuados[objetoNombre] = true;

        // Avanzar etapa solo si coincide con el orden esperado
        if (etapas[etapaActual] == objetoNombre)
        {
            etapaActual++;

            if (etapaActual >= etapas.Count)
            {
                Debug.Log("¡Todas las etapas completadas! Reiniciando...");
                InicializarEtapas();
            }
        }
        else
        {
            Debug.Log("Intentaste con " + objetoNombre + " pero la etapa actual es " + etapas[etapaActual]);
        }

        ActualizarUI();
    }

    private void ActualizarUI()
    {
        // Mostrar etapa actual
        if (etapaTexto != null)
        {
            string nombreEtapa = etapaActual < etapas.Count ? etapas[etapaActual] : "Completado";
            etapaTexto.text = $"Etapa actual: {Mathf.Min(etapaActual + 1, etapas.Count)}/{etapas.Count} -> {nombreEtapa}";
        }

        // Mostrar progreso por objeto
        if (marcadorTexto != null)
        {
            string texto = "PROGRESO (Ronda actual)\n";
            foreach (var etapa in etapas)
            {
                string estado = objetosInteractuados[etapa] ? "Sí" : "No";
                texto += etapa + ": " + estado + "\n";
            }
            marcadorTexto.text = texto;
        }
    }
}
