using UnityEngine;
using UnityEngine.UI;

public class ToggleLargeMap : MonoBehaviour
{
    RectTransform minimapSize;
    private InputSystem_Actions controls;

    enum MapState
    {
        Off,
        Small,
        Large
    }

    public bool[] isOpen = {false, false, false, false, false};

    MapState mapState = MapState.Small;
    public Sprite clear;

    private void OnEnable()
    {
        if (controls == null)
            controls = new InputSystem_Actions();

        controls.Enable();
    }

    private void OnDisable()
    {
        if (controls != null)
            controls.Disable();
    }

    void Start()
    {
        minimapSize = GetComponent<RectTransform>();
    }

    void Update()
    {
        if (controls.Player.ToggleLargeMap.triggered)
        {
            NextState();
            ApplyState();
        }
    }

    void NextState()
    {
        mapState = (MapState)(((int)mapState + 1) % 3);
    }

    void ToggleMap(bool state)
    {
        GetComponent<RawImage>().enabled = state;
        for (int i = 0; i < transform.childCount; i++)
        {
            if (isOpen[i]) transform.GetChild(i).GetComponent<Image>().color = Color.red;

            else transform.GetChild(i).GetComponent<Image>().color = Color.white;

            transform.GetChild(i).gameObject.SetActive(state);
        }
    }

    public void RefreshMap()
    {
        ApplyState();
    }

    public void GrandClear(int index)
    {
        transform.GetChild(index).GetComponent<Image>().sprite = clear;
    }

    void ApplyState()
    {
        switch (mapState)
        {
            case MapState.Off:
                ToggleMap(false);
                break;

            case MapState.Small:
                ToggleMap(true);
                minimapSize.anchoredPosition = new Vector2(785, 365);
                minimapSize.sizeDelta = new Vector2(700, 700);
                break;

            case MapState.Large:
                minimapSize.anchoredPosition = new Vector2(0, 0);
                minimapSize.sizeDelta = new Vector2(2000, 2000);
                break;
        }
    }
}