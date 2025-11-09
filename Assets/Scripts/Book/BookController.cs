using UnityEngine;

public class BookController : MonoBehaviour
{
    [Header("UI")]
    public GameObject bookRoot; // referencia al BookUI
    
    [Header("Player control")]
    public MonoBehaviour playerController; // PlayerController
    
    private bool bookOpen = false;

    void Start()
    {
        if (bookRoot != null) bookRoot.SetActive(false);
    }

    void Update()
    {
        if (!bookOpen) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CloseBook();
        }
    }

    public void OpenBook()
    {
        bookOpen = true;
        if (bookRoot != null) bookRoot.SetActive(true);

        if (playerController != null) playerController.enabled = false;
        Cursor.visible = true;
    }

    public void CloseBook()
    {
        bookOpen = false;
        if (bookRoot != null) bookRoot.SetActive(false);

        if (playerController != null) playerController.enabled = true;
        Cursor.visible = false;
    }
}
