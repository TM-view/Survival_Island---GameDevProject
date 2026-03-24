using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;
using System.Linq;
using System;

public class MouseFollower : MonoBehaviour 
{
    [Header("UI References")]
    [SerializeField] private GameObject visualContainer; // ลากตัวลูก (VisualContainer) มาใส่
    [SerializeField] private Image itemIcon;
    [SerializeField] private TextMeshProUGUI amountText;

    public Sprite[] canplaceSprite;
    Sprite wantPlaceSprite;
    public ItemObject[] placeItemSO;
    public GameObject[] placeObject;
    public float placeRange = 3f;
    public bool canplace = false;
    public InventoryManager inventoryManager;
    public Transform playerTransform;
    public GameObject Objective;
    public GameObject craftingZone;
    public event Action<InventorySlot> OnGrabbedItemChanged;

    private void Start()
    {
        InventoryManager.Instance.OnGrabbedItemChanged += RefreshUI;
        RefreshUI(InventoryManager.Instance.GetGrabbedSlot());
    }

    private void OnDestroy()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnGrabbedItemChanged -= RefreshUI;
    }

    private void Update()
    {
        // ระบบใหม่: อ่านค่าตำแหน่งเมาส์ปัจจุบันจากฮาร์ดแวร์โดยตรง
        if (visualContainer.activeSelf)
        {
            UpdatePosition();
        }
    }

    private void RefreshUI(InventorySlot slot)
    {
        if (slot == null || slot.item == null || slot.amount <= 0)
        {
            visualContainer.SetActive(false);
            return;
        }

        visualContainer.SetActive(true);

        itemIcon.sprite = slot.item.itemSprite;
        itemIcon.enabled = true;

        if (canplaceSprite.Contains(itemIcon.sprite))
        {
            canplace = true;
            wantPlaceSprite = itemIcon.sprite;
        } 
        else canplace = false;
        
        if(slot.amount > 1)
        {
            amountText.text = slot.amount.ToString();
            amountText.enabled = true;
        }
        else
        {
            amountText.text = "";
        }

        UpdatePosition();
    }

    private void UpdatePosition()
    {
        if (Mouse.current != null)
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();
            
            // ดึง RectTransform ของ Canvas ออกมาอ้างอิง
            RectTransform canvasRect = visualContainer.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
            RectTransform m_RectTransform = GetComponent<RectTransform>();

            // ดึง Camera ที่ใช้ Render UI (ปกติคือ Main Camera)
            Camera uiCamera = Camera.main; 

            Vector2 localPoint;
            // เปลี่ยนจาก null เป็น uiCamera
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect, 
                mousePosition, 
                uiCamera, 
                out localPoint
            );

            m_RectTransform.anchoredPosition = localPoint;

            Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(mousePosition);

            if (!craftingZone.activeSelf && canplace && Vector2.Distance(mouseWorld, new Vector2(playerTransform.position.x, playerTransform.position.y)) <= placeRange)
            {
                itemIcon.color = Color.white;
                if (Input.GetMouseButtonDown(0))
                {
                    GameObject placeObj = Instantiate(placeObject[System.Array.IndexOf(canplaceSprite, wantPlaceSprite)], 
                    new Vector3(mouseWorld.x, mouseWorld.y, 0f), 
                    Quaternion.identity);

                    placeObj.transform.SetParent(Objective.transform);
                    inventoryManager.RemoveGrabbedItem();
                }
            }
            else if (!craftingZone.activeSelf && canplace && Vector2.Distance(mouseWorld, new Vector2(playerTransform.position.x, playerTransform.position.y)) > placeRange)
            {
                itemIcon.color = Color.red;
            }
            else
            {
                itemIcon.color = Color.white;
            }
        }
    }

}