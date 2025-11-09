using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class MenuController : MonoBehaviour
{
    [Header("UI")]
    public GameObject menuRoot;       
    public static bool isMenuOpen = false;

    public Button[] optionButtons;        
    public TextMeshProUGUI[] optionLabels;

    [Header("Player control")]
    public MonoBehaviour playerController; 

    [Header("Interaction UI")]
    public GameObject interactLabel; // <-- arrastra aquí tu InteractLabel

    private int currentIndex = 0;
    private bool menuOpen = false;

    void Start()
    {
        if (menuRoot != null) menuRoot.SetActive(false);
    }

    void Update()
    {
        if (!menuOpen) return;

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            currentIndex = (currentIndex + 1) % optionButtons.Length;
            UpdateSelection();
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            currentIndex = (currentIndex - 1 + optionButtons.Length) % optionButtons.Length;
            UpdateSelection();
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.E))
        {
            optionButtons[currentIndex].onClick.Invoke();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CloseMenu();
        }
    }

    void UpdateSelection()
    {
        EventSystem.current.SetSelectedGameObject(optionButtons[currentIndex].gameObject);

        for (int i = 0; i < optionLabels.Length; i++)
        {
            if (i == currentIndex)
            {
                optionLabels[i].color = Color.cyan;
                optionLabels[i].fontStyle = FontStyles.Bold;
            }
            else
            {
                optionLabels[i].color = Color.white;
                optionLabels[i].fontStyle = FontStyles.Normal;
            }
        }
    }

    public void OpenMenu()
    {
        menuOpen = true;
        if (menuRoot != null) menuRoot.SetActive(true);

        if (playerController != null) playerController.enabled = false;

        currentIndex = 0;
        UpdateSelection();
        Cursor.visible = true;

        // 🔥 Ocultar el InteractLabel cuando se abre el menú
        if (interactLabel != null)
            interactLabel.SetActive(false);
    }

    public void CloseMenu()
    {
        menuOpen = false;
        if (menuRoot != null) menuRoot.SetActive(false);

        if (playerController != null) playerController.enabled = true;

        Cursor.visible = false;
           
    // ✅ Reactivar el InteractLabel al cerrar menú
        if (interactLabel != null)
            interactLabel.SetActive(true);
    }

    public void OnOption_Inventario()
    {
        Debug.Log("Inventario seleccionado");
    }

    public void OnOption_Misiones()
    {
        Debug.Log("Misiones seleccionado");
    }

    public void OnOption_Close()
    {
        Debug.Log("Cerrar menú pulsado");
        CloseMenu();
    }
}
