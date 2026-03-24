using UnityEngine;

public class ResourceInteract : MonoBehaviour
{
    public ItemDrop itemDropTemplate;
    public ResourceSO resourceSO;

    public void WhatDrop()
    {
        ItemObject[] itemOBJ = resourceSO.itemObjectsCanDrop;
        if (itemOBJ.Length == 0)
            return;

        for (int i = 0; i < itemOBJ.Length; i++)
        {
            float random = Random.value;

            if (random <= resourceSO.rateDrop[i])
            {
                int amount = Random.Range(
                    resourceSO.minItemAmount[i],
                    resourceSO.maxItemAmount[i] + 1
                );
                
                int stackSize = itemOBJ[i].maxStack;

                while (amount > 0)
                {
                    int dropAmount = Mathf.Min(stackSize, amount);

                    Vector3 pos = transform.position + new Vector3(0.5f, 0f, 0);
                    itemDropTemplate.DropItemToGround(pos, itemOBJ[i], dropAmount);

                    amount -= dropAmount;
                }
            }
        }
        Destroy(gameObject);
    }
}
