using UnityEngine;

public class ExitDun : MonoBehaviour
{
    public GenBossRoom genBossRoom;
    void OnCollisionEnter2D(Collision2D col)
    {
        if (!col.gameObject.CompareTag("Player") && !ScenePortalManager.Instance.canExitDungeon()) return;

        genBossRoom.CloseBossRoom();
        ScenePortalManager.Instance.ExitDungeon();
        ScenePortalManager.Instance.BossRoomTrigger(false);
    }
}
