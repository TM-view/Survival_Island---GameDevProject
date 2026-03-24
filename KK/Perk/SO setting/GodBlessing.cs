using UnityEngine;

[CreateAssetMenu(fileName = "HolyBlessing", menuName = "Perks/Active/HolyBlessing")]
public class HolyBlessingSO : ActivePerkSO 
{
    [Header("duration Effect")]
    public float effectDuration = 1.0f;

    [Header("Skill 1: Holy Heal (Q)")]
    public float healAmount = 30f;
    public Color healColor = Color.green;

    [Header("Skill 2: Divine Will (E)")]
    public Color reviveColor = Color.yellow;

    Health health;

    public override void Execute(GameObject user, Vector2 direction, int skillIndex) 
    {
        health = user.GetComponent<Health>();
        SpriteRenderer sr = user.GetComponentInChildren<SpriteRenderer>();
        
        Debug.Log(skillIndex);
        if (health == null) return;

        if (skillIndex == 0) 
        {
            // --- Skill 1: Heal ---
            health.Heal(healAmount);
            Debug.Log("Healed!");
            user.GetComponent<MonoBehaviour>().StartCoroutine(ChangeColorRoutine(sr, Color.green));
        } 
            //--- Skill 2 Immortal ---
        else if(!health.immortality)
        {
            health.immortality = true;

            Debug.Log("Immortal");
            user.GetComponent<MonoBehaviour>().StartCoroutine(ChangeColorRoutine2(sr, Color.yellow));
        }
    }

    // ฟังก์ชันจัดการเรื่องเวลา
    private System.Collections.IEnumerator ChangeColorRoutine2(SpriteRenderer sr, Color targetColor)
    {
        sr.color = targetColor;
        Debug.Log("Yellow");
        yield return new WaitForSeconds(effectDuration); // รอ 1 วินาที
        
        health.immortality = false;
        
        if (sr != null) // เช็คเผื่อ Object ถูกทำลายไประหว่างรอ
            sr.color = Color.white;
    }
    private System.Collections.IEnumerator ChangeColorRoutine(SpriteRenderer sr, Color targetColor)
    {
        if (sr.color != Color.yellow)
        {
        Debug.Log("Green");
        sr.color = targetColor;
        
        yield return new WaitForSeconds(effectDuration / 2); // รอ 1 วินาที
        
        if (sr != null && sr.color == targetColor) // เช็คเผื่อ Object ถูกทำลายไประหว่างรอ
            sr.color = Color.white;;
        }
    }
}