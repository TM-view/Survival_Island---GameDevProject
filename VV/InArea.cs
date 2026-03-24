using UnityEngine;

public class InArea : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
       if (collision.CompareTag("Player"))
        {
            CraftManager craft = GameObject.FindWithTag("CraftingManager").GetComponent<CraftManager>();
            if (transform.tag == "crafting_table") craft.inCraftingTable = true;
            if (transform.tag == "furnace") craft.inFurnace = true;
            if (transform.tag == "enchanting_table") craft.inEnchantingTable = true;
        } 
    }

    void OnTriggerExit2D(Collider2D collision)
    {
       if (collision.CompareTag("Player"))
        {
            CraftManager craft = GameObject.FindWithTag("CraftingManager").GetComponent<CraftManager>();
            if (transform.tag == "crafting_table") craft.inCraftingTable = false;
            if (transform.tag == "furnace") craft.inFurnace = false;
            if (transform.tag == "enchanting_table") craft.inEnchantingTable = false;
        } 
    }
}
