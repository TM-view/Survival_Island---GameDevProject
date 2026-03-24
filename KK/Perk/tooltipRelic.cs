using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class PerkTooltip : MonoBehaviour
{
    public static PerkTooltip Instance;

    public GameObject tooltipWindow;
    public TextMeshProUGUI perkNameText;

    public Vector2 offset = new Vector2(15f, 15f);

    void Awake()
    {
        Instance = this;
        tooltipWindow.SetActive(false);
    }

    void Update()
    {
        if(!tooltipWindow.activeSelf) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        tooltipWindow.transform.position = mousePos + offset; 
    }

    public void Show(string name)
    {
        tooltipWindow.SetActive(true);
        tooltipWindow.transform.SetAsLastSibling();

        perkNameText.text = name;
    }

    public void Hide()
    {
        tooltipWindow.SetActive(false);
    }
}