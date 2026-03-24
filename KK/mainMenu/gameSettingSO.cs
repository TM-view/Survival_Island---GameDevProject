using UnityEngine;

[CreateAssetMenu(fileName = "GameSettings", menuName = "Settings/GameSettings")]
public class GameSettingsSO : ScriptableObject
{
    [Header("fov")]
    [Range(5f, 10f)]
    public float cameraSize = 5f;

    [Header("Audio")]
    public float masterVolume = 0.75f;
    public float musicVolume = 0.75f;
    public float sfxVolume = 0.75f;
    public bool masterMute = false;
    public bool msMuted = false;
    public bool sfxMuted = false;
}