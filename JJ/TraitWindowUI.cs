using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public enum CleanseMode
{
    RemoveOneDebuff,
    RemoveAllDebuffs
}
public class TraitWindowUI : MonoBehaviour
{
    [Header("Window")]
    public GameObject window;

    [Header("Left (Buff)")]
    public Image leftIcon;
    public TMP_Text leftName;
    public TMP_Text leftDescription;
    public Button leftButton;

    [Header("Right (Cleanse)")]
    public Image rightIcon;
    public Sprite[] cures; 
    public TMP_Text rightName;
    public Button rightButton;

    [Header("Buff Pool")]
    public PassivePerkSO[] buffPool;

    private PassivePerkSO currentBuff;
    private CleanseMode currentMode;

    private GameObject player;
    private PerkManager perkManager;
    private CorruptionManager corruptionManager;
    private PlayerStatsHandler playerStatsHandler;
    PassivePerkSO previewDebuff;
    public GenBossRoom genBossRoom;


    RectTransform windowRect;
    Vector2 hiddenPos = new Vector2(9999, 0);
    Vector2 showPos = Vector2.zero;
    void Start()
    {
        windowRect = window.GetComponent<RectTransform>();

        player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            perkManager = player.GetComponent<PerkManager>();
            corruptionManager = player.GetComponent<CorruptionManager>();
            playerStatsHandler = player.GetComponent<PlayerStatsHandler>();
        }

        windowRect.anchoredPosition = hiddenPos;
    }

    public void OpenUI(CleanseMode mode)
    {
        windowRect.anchoredPosition = showPos;

        currentMode = mode;

        SetupLeftOption();
        SetupRightOption();
    }

    void SetupLeftOption()
    {
        currentBuff = buffPool[UnityEngine.Random.Range(0, buffPool.Length)];
        leftIcon.sprite = currentBuff.perkIcon;
        leftName.text = currentBuff.perkName;
        leftDescription.text = currentBuff.description;

        leftButton.onClick.RemoveAllListeners();
        leftButton.onClick.AddListener(SelectBuff);
    }

    void SetupRightOption()
    {
        if (currentMode == CleanseMode.RemoveOneDebuff)
        {
            rightIcon.sprite = cures[0];
            previewDebuff = GetRandomDebuff();

            if (previewDebuff != null)
            {
                rightName.text =
                    "Remove Debuff: " + previewDebuff.perkName +
                    "\nDecrease Corruption by 1";

                rightButton.interactable = true;
            }
            else
            {
                rightName.text =
                    "No debuff to remove\nDecrease Corruption by 1";

                rightButton.interactable = false;
            }
        }
        else
        {
            rightIcon.sprite = cures[1];
            rightName.text =
                "Remove all debuffs\nSet Corruption to 0";

            rightButton.interactable = true;
        }

        rightButton.onClick.RemoveAllListeners();
        rightButton.onClick.AddListener(SelectCleanse);
    }

    void SelectBuff()
    {
        perkManager.AddStatusEffect(currentBuff);
        Debug.Log("Selected Buff: " + currentBuff.perkName);
        foreach (BasePerkSO effect in RelicDataTracker.InGameStatusEffects)
        {
            Debug.Log(effect.perkName);
        }
        // TODO: เรียกระบบเพิ่ม Buff ของคุณ
        // playerBuffSystem.AddBuff(currentBuff);

        CloseUI();
    }

    void SelectCleanse()
    {
        if (currentMode == CleanseMode.RemoveOneDebuff)
        {
            if (previewDebuff != null)
            {
                perkManager.RemoveStatusEffectByName(previewDebuff.perkName);
            }

            // ลด corruption 1
            playerStatsHandler.currentCorruption = 0;
            if (playerStatsHandler.corruptionFullCount > 0)
                playerStatsHandler.corruptionFullCount -= 1;
        }
        else
        {
            Debug.Log("Remove all debuffs and reset corruption");

            perkManager.ClearAllDebuffs();

            // reset corruption
            playerStatsHandler.currentCorruption = 0;
            playerStatsHandler.corruptionFullCount = 0;
        }

        CloseUI();
    }

    void CloseUI()
    {
        windowRect.anchoredPosition = hiddenPos;

        if (ScenePortalManager.Instance.canExitDungeon())
        {
            genBossRoom.CloseBossRoom();
            ScenePortalManager.Instance.ExitDungeon();
            ScenePortalManager.Instance.BossRoomTrigger(false);
        }
    }

    PassivePerkSO GetRandomDebuff()
    {
        List<PassivePerkSO> debuffs = new List<PassivePerkSO>();

        foreach (BasePerkSO effect in RelicDataTracker.InGameStatusEffects)
        {
            PassivePerkSO perk = effect as PassivePerkSO;

            if (perk != null && perk.category == PerkCategory.Debuff)
            {
                debuffs.Add(perk);
            }
        }

        if (debuffs.Count == 0)
            return null;

        int index = UnityEngine.Random.Range(0, debuffs.Count);

        return debuffs[index];
    }
}
