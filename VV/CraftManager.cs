using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class CraftManager : MonoBehaviour
{
    public bool inCraftingTable = false;
    public bool inFurnace = false;
    public bool inEnchantingTable = false;

    public InventoryData playerInventory;

    public GameObject crafting;
    public RecipeSO[] recipes;

    public GameObject craftingTemplate;
    public GameObject craftContent;

    public GameObject materialTemplate;
    public GameObject materialContent;

    public Button createButton;
    public Text description;

    public InventoryDisplay inventoryDisplay;

    private InputSystem_Actions controls;
    private bool isOpen = false;

    public AudioClip craftingSound;

    void Awake()
    {
        recipes = Resources.LoadAll<RecipeSO>("RecipeSO");
    }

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
        Active();
    }

    void Active()
    {
        crafting.SetActive(isOpen);
    }

    void FetchCraft()
    {
        foreach (Transform child in craftContent.transform)
            Destroy(child.gameObject);

        foreach (Transform child in materialContent.transform)
            Destroy(child.gameObject);

        if (!isOpen) return;

        foreach (RecipeSO recipe in recipes)
        {
            bool correctStation =
                (!recipe.needCraftingTable || inCraftingTable) &&
                (!recipe.needFurnace || inFurnace) &&
                (!recipe.needEnchantingTable || inEnchantingTable);

            if (!correctStation) continue;

            bool haveMaterial = false;

            foreach (var slot in playerInventory.slots)
            {
                if (slot.item == null) continue;

                if (recipe.craftingMaterial.Contains(slot.item))
                {
                    haveMaterial = true;
                    break;
                }
            }

            if (!haveMaterial) continue;

            GameObject craft = Instantiate(craftingTemplate, craftContent.transform);

            craft.transform.GetChild(0).GetComponent<Image>().sprite = recipe.result.itemSprite;

            Button btn = craft.GetComponent<Button>();
            btn.onClick.AddListener(() => OnCraftClick(recipe));
        }
    }

    public void OnCraftClick(RecipeSO recipe)
    {
        foreach (Transform child in materialContent.transform)
            Destroy(child.gameObject);

        for (int i = 0; i < recipe.craftingMaterial.Length; i++)
        {
            ItemObject material = recipe.craftingMaterial[i];

            GameObject mat = Instantiate(materialTemplate, materialContent.transform);

            Image img = mat.transform.GetChild(0).GetComponent<Image>();
            img.sprite = material.itemSprite;

            Text text = mat.transform.GetChild(1).GetComponent<Text>();
            text.text = recipe.requiredAmount[i].ToString();
        }

        WriteDescription(recipe.result);

        createButton.onClick.RemoveAllListeners();
        createButton.onClick.AddListener(() => OnCreateClick(recipe));
    }

    public void OnCreateClick(RecipeSO recipe)
    {
        // ตรวจว่าของพอไหม
        for (int i = 0; i < recipe.craftingMaterial.Length; i++)
        {
            ItemObject requiredItem = recipe.craftingMaterial[i];
            int requiredAmount = recipe.requiredAmount[i];

            int total = 0;

            foreach (var slot in playerInventory.slots)
            {
                if (slot.item == requiredItem)
                    total += slot.amount;
            }

            if (total < requiredAmount)
                return;
        }

        // ลบวัตถุดิบ
        for (int i = 0; i < recipe.craftingMaterial.Length; i++)
        {
            ItemObject requiredItem = recipe.craftingMaterial[i];
            int requiredAmount = recipe.requiredAmount[i];

            foreach (var slot in playerInventory.slots)
            {
                if (slot.item != requiredItem) continue;

                int remove = Mathf.Min(slot.amount, requiredAmount);

                slot.amount -= remove;
                requiredAmount -= remove;

                if (slot.amount <= 0)
                {
                    slot.item = null;
                    slot.amount = 0;
                }

                if (requiredAmount <= 0)
                    break;
            }
        }
        
        InventoryManager.Instance.AddItem(recipe.result, recipe.resultAmount);
        AudioManager.Instance.PlaySFX(craftingSound);
        inventoryDisplay.RefreshAllSlots();
    }

    void WriteDescription(ItemObject result)
    {
        switch (result)
        {
            case WeaponSO weapon:
                description.text = $"{result.itemDescription}\nDMG : {weapon.weaponPower}\nAxeDMG : {weapon.axePower}\nPickaxeDMG : {weapon.pickaxePower}";
                break;

            case ArmorObject armor:
                description.text = $"{result.itemDescription}\nArmorType : {armor.armorType}\nDefense : {armor.defense}";
                break;

            case AccessoryObject accessory:
                description.text = description.text =
                                    $"{result.itemDescription}\nMaxmana : {accessory.bonusMaxMana}" +
                                    $"\nDef : {accessory.bonusDefense}" +
                                    $"\nMovespeed : {accessory.bonusMovementSpeed}";
                break;

            case ConsumableSO consumable:
                description.text = $"{result.itemDescription}\nReHealth : {consumable.healthRestore / consumable.healthRegenTime}\nReMana : {consumable.manaRestore}\nReHunger : {consumable.hungerRestore}\nReHealth x {consumable.healthRegenTime}\nReMana x {consumable.manaRegenTime}";
                break;

            default:
                description.text = result.itemDescription;
                break;
        }
    }

    void Update()
    {
        if (controls.Player.ToggleInventory.triggered)
        {
            isOpen = !isOpen;

            Active();
            FetchCraft();
        }
    }
}