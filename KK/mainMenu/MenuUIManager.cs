using UnityEngine;
using UnityEngine.UI;

public class MenuUIManager : MonoBehaviour
{
    public static MenuUIManager Instance { get; private set; }
    public AudioClip menuMusic;
    public AudioClip clickSound;
    [Header("UI Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject RelicPanel;
    [SerializeField] private GameObject UpgradePanel;
    [SerializeField] private GameObject SettingPanel;

    


    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        AudioManager.Instance.PlayMusic(menuMusic);
    }


    // ฟังก์ชันสำหรับ State เรียกใช้
    public void ShowMainMenu(bool isActive)
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(isActive);
    }

    public void ShowCharacterMockup(bool isActive)
    {
        if (RelicPanel != null) RelicPanel.SetActive(isActive);
    }

    public void ShowUpgrade(bool isActive)
    {
        if(UpgradePanel != null) UpgradePanel.SetActive(isActive);
    }

    public void ShowSetting(bool isActive)
    {
        if(SettingPanel != null) SettingPanel.SetActive(isActive);
    }

    public void QuitGame()
    {
        Debug.Log("Game is exiting..."); // พ่น Log บอกเพื่อให้รู้ว่ากดติดใน Editor

        // 1. คำสั่งสำหรับปิดโปรแกรมเมื่อ Build เป็น .exe หรือ .app แล้ว
        Application.Quit();

        // 2. คำสั่งสำหรับหยุดการรันในหน้า Unity Editor (ช่วยให้เราเช็คได้ว่าปุ่มทำงาน)
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    public void OpenMainMenu()
    {
        PlayClick();
        GameStateMachine.Instance.ChangeState(new MainMenuState());
    }

    public void OpenPerk()
    {
        PlayClick();
        GameStateMachine.Instance.ChangeState(new RelicBuildState());
        
    }

    public void OpenUpgrade()
    {
        PlayClick();
        GameStateMachine.Instance.ChangeState(new UpgradeState());
    }

    public void OpenSetting()
    {
        PlayClick();
        GameStateMachine.Instance.ChangeState(new SettingState());
    }

    public void PlayClick()
    {
        AudioManager.Instance.PlaySFX(clickSound);
    }

}