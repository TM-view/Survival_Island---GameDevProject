using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameStateMachine : MonoBehaviour
{
    public static GameStateMachine Instance { get; private set; }
    public IGameState CurrentState { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // อย่าเพิ่งใช้ DontDestroyOnLoad ถ้ายังจัดการเรื่องตัวซ้ำไม่ได้
            Debug.Log($"<color=green>Instance Set on: {gameObject.name}</color>");
        }
        else if (Instance != this)
        {
            // ถ้าเจอตัวซ้ำ ให้เช็คว่าเรากำลังจะทำลายตัวที่มีข้อมูลสำคัญหรือเปล่า
        Debug.LogWarning($"<color=yellow><b>[WARNING]</b></color> Duplicate found! Destroying {gameObject.name}. " +
                         $"Current Instance is on: {Instance.gameObject.name}");
        Destroy(gameObject);
        }
    }

    private void Start()
    {
        // เริ่มต้นเกมที่สถานะ Gameplay
        ChangeState(new MainMenuState());
    }

    private void Update()
    {
        // ส่งต่อการ Update ให้ State ปัจจุบันจัดการ
        CurrentState?.OnUpdate();
    }

    public void ChangeState(IGameState newState)
    {
        CurrentState?.OnExit();
        CurrentState = newState;
        CurrentState.OnEnter();
        Debug.Log($"Game State Changed to: {newState.GetType().Name}");
    }


    public void LoadWorldScene()
    {
        StartCoroutine(LoadGameplayRoutine("OverWorld"));
    }

    private IEnumerator LoadGameplayRoutine(string sceneName)
    {
        // ปิด UI ก่อนโหลด (ถ้ามี)
        if (MenuUIManager.Instance != null)
            MenuUIManager.Instance.ShowCharacterMockup(false);

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        while (!op.isDone)
        {
            yield return null;
        }
        
        // เมื่อโหลดเสร็จแล้วค่อยเปลี่ยน State เป็น Gameplay
        ChangeState(new GameplayState());
        Debug.Log($"<color=green>Scene {sceneName} Loaded and State Changed.</color>");
    }

    private void OnDestroy()
    {
        // ดูว่ามันตายตอนไหน และใครเป็นคนสั่ง (ถ้าเรียกผ่านโค้ด StackTrace จะบอกได้)
        Debug.Log($"<color=red><b>[UI Alert]</b></color> {gameObject.name} is being DESTROYED!", this);
    }
}