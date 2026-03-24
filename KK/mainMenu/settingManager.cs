using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public enum AudioType { Master, Music, SFX }

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance { get; private set; }

    [Header("Data & Control")]
    public GameSettingsSO settings;
    public AudioMixer mainMixer;
    private float currentMastersound;

    [Header("UI Icons")]
    public Image masterIcon;
    public Image musicIcon;
    public Image sfxIcon;
    public Sprite soundOn;
    public Sprite soundOff;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        ApplyAllSettings(); // เปลี่ยนมาเรียกตัวรวมเพื่อให้ครบทุกส่วน
    }

    // --- สำหรับ Slider (UI) ---
    public void SetMasterVolume(float value)
    {
        settings.masterVolume = value;
        ApplyMasterVolume(); // ✅ ถูก
    }

    public void SetMusicVolume(float value)
    {
        settings.musicVolume = value;
        ApplyMusicVolume(); // คำนวณเสียงใหม่โดยเช็ค Mute ด้วย
    }

    public void SetSFXVolume(float value)
    {
        settings.sfxVolume = value;
        ApplySFXVolume();
    }

    // --- สำหรับ Toggle (UI) ---
    public void ToggleMasterMute()
    {
        settings.masterMute = !settings.masterMute;
        ApplyMasterVolume();
        UpdateIcon(AudioType.Master);
    }

    public void ToggleMusicMute()
    {
        settings.msMuted = !settings.msMuted;
        ApplyMusicVolume();
        UpdateIcon(AudioType.Music);
    }

    public void ToggleSFXMute()
    {
        settings.sfxMuted = !settings.sfxMuted;
        ApplySFXVolume();
        UpdateIcon(AudioType.SFX);
    }

    // --- Logic การคำนวณเสียง (หัวใจหลัก) ---
    public void ApplyMasterVolume()
    {
        float targetVal = settings.masterMute ? -80f : Mathf.Log10(Mathf.Max(0.0001f, settings.masterVolume)) * 20;
        Debug.Log($"Setting Master Vol to: {targetVal} | Muted: {settings.masterMute}");
        mainMixer.SetFloat("masterVol", targetVal);
        
    }

    public void ApplyMusicVolume()
    {
        // ถ้า Mute ให้ส่ง -80f ถ้าไม่ ให้ใช้ค่าจาก Slider
        float targetVal = settings.msMuted ? -80f : Mathf.Log10(Mathf.Max(0.0001f, settings.musicVolume)) * 20;
        Debug.Log($"Setting music Vol to: {targetVal} | Muted: {settings.msMuted}");
        mainMixer.SetFloat("musicVol", targetVal);
    }

    public void ApplySFXVolume()
    {
        float targetVal = settings.sfxMuted ? -80f : Mathf.Log10(Mathf.Max(0.0001f, settings.sfxVolume)) * 20;
        Debug.Log($"Setting sfx Vol to: {targetVal} | Muted: {settings.sfxMuted}");
        mainMixer.SetFloat("sfxVol", targetVal);
    }


    // ใช้สำหรับ Slider ในหน้า UI (ตั้ง Min 5, Max 10 ใน Inspector ของ Slider ด้วย)
    public void SetCameraSize(float value)
    {
        // บีบค่าให้อยู่ในช่วง 5 - 10
        settings.cameraSize = Mathf.Clamp(value, 5f, 10f);
        ApplyCameraSettings();
    }

    // ฟังก์ชันสำหรับบังคับค่า Size ให้กล้องในซีน
    public void ApplyCameraSettings()
    {
        Camera mainCam = Camera.main;
        if (mainCam != null && mainCam.orthographic)
        {
            mainCam.orthographicSize = settings.cameraSize;
        }
    }

    // --- ฟังก์ชันรวมสำหรับ GameplayState เรียกตอน OnEnter ---
    public void ApplyAllSettings()
    {
        ApplyMasterVolume();   // ต้องมี
        ApplyMusicVolume();
        ApplySFXVolume();
        ApplyCameraSettings();
    }

    public void UpdateIcon(AudioType type)
    {
        // ประกาศตัวแปรชั่วคราวเพื่อเก็บค่าที่จะตรวจสอบ
        bool isMuted = false;
        Image targetImage = null;

        // ใช้ switch case เพื่อเลือก "ข้อมูล" และ "เป้าหมาย"
        switch (type)
        {
            case AudioType.Master:
                isMuted = settings.masterMute;
                targetImage = masterIcon;
                break;

            case AudioType.Music:
                isMuted = settings.msMuted;
                targetImage = musicIcon;
                break;

            case AudioType.SFX:
                isMuted = settings.sfxMuted;
                targetImage = sfxIcon;
                break;
                
            default:
                Debug.LogWarning("AudioType ไม่ถูกต้อง");
                return;
        }

        // สลับภาพตามสถานะที่เลือกมาได้จาก case ด้านบน
        if (targetImage != null)
        {
            targetImage.sprite = isMuted ? soundOff : soundOn;
        }
    }
}