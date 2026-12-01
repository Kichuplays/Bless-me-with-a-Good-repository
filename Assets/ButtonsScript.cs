
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class ButtonsScript : MonoBehaviour
{
    [Header("Main Menu")]
    public GameObject mainPanel;

    [Header("Sub Menus")]
  
    public GameObject soulPanel;
    public GameObject itemsPanel;

    [Header("Flee")]
    public UnityEvent onFlee;

    private void Start()
    {
        ShowMainMenu();
    }

    private void Update()
    {
        // Press Escape to return to the main menu.
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ShowMainMenu();
        }
    }

    public void ShowMainMenu()
    {
        mainPanel.SetActive(true);

     

        soulPanel.SetActive(false);
        itemsPanel.SetActive(false);
    }

   

    public void OpenSoulPanel()
    {
        CloseAllPanels();
        soulPanel.SetActive(true);
    }

    public void OpenItemsPanel()
    {
        CloseAllPanels();
        itemsPanel.SetActive(true);
    }

    public void FleeBattle()
    {
        onFlee?.Invoke();
    }

    private void CloseAllPanels()
    {
        mainPanel.SetActive(false);

       

        soulPanel.SetActive(false);
        itemsPanel.SetActive(false);
    }
}
