using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PerkDisplayItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private BasePerkSO perkData;

    public void SetData(BasePerkSO data)
    {
        perkData = data;
        // เปลี่ยนรูปไอคอนให้ตรงกับข้อมูล
        if (perkData != null) GetComponent<Image>().sprite = perkData.perkIcon;
    }

    public void OnClickItem() {
        if (perkData != null && RelicUIManager.Instance != null) {
            RelicUIManager.Instance.SelectPerk(perkData);
        }
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (perkData != null && PerkTooltip.Instance != null)
            PerkTooltip.Instance.Show(perkData.perkName + "\n" + perkData.description);// หรือใส่ Description เพิ่มได้
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (PerkTooltip.Instance != null) PerkTooltip.Instance.Hide();
    }
}