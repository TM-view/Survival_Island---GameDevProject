using UnityEngine;

// --- Base Class ---
public abstract class BasePerkSO : ScriptableObject {
    public string perkName;
    public Sprite perkIcon;
    [TextArea] public string description;
}

