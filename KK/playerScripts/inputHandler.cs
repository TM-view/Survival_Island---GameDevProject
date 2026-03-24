using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class InputHandler : MonoBehaviour
{   
    public static InputHandler Instance { get; private set; }
    
    [Header("References")]
    [SerializeField] private InventoryManager inventory;
    
    private InputSystem_Actions controls;

    private System.Action<InputAction.CallbackContext> toggleAction;

    void Awake()
    {
        if (Instance == null) 
        {
            Instance = this;
        }
        else if (Instance != this) {
            Debug.LogWarning("Duplicate InputHandler found, destroying component only.");
            Destroy(this); // เปลี่ยนจาก gameObject เป็น this เพื่อไม่ให้ Player ทั้งตัวหาย
            return;
        }

        if (controls == null)
            controls = new InputSystem_Actions();
    }


    void Start() // เปลี่ยนจาก OnEnable เป็น Start
    {
        Debug.Log("Hello");
        StartCoroutine(WaitAndBindInputs());
    }

    void OnEnable()
    {
        if (controls == null) controls = new InputSystem_Actions();
        controls.Enable();

        Debug.Log("<color=cyan>[InputHandler]</color> OnEnable called.");
    }

    private void OnDisable()
    {
        if (controls != null)
        {
            // ยกเลิก Event ทั้งหมดเพื่อความปลอดภัย
            controls.Player.ToggleInventory.performed -= OnToggleInventoryPerformed;
            controls.Player.UseItem.performed -= OnUseItemPerformed;
            controls.Player.ScrollWheel.performed -= OnScrollPerformed;
            UnbindSlotInputs();

            controls.Disable();
        }
    }

    private void OnToggleInventoryPerformed(InputAction.CallbackContext ctx)
    {
        if (GameStateMachine.Instance != null && GameStateMachine.Instance.CurrentState != null)
        {
            GameStateMachine.Instance.CurrentState.OnInventoryTogglePressed();
        }
    }

    private void OnUseItemPerformed(InputAction.CallbackContext ctx)
    {
        if (GameStateMachine.Instance != null && GameStateMachine.Instance.CurrentState != null)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            GameStateMachine.Instance.CurrentState.OnUseItemPressed(mousePos);
        }
    }

    private void OnScrollPerformed(InputAction.CallbackContext context)
    {
        if (GameStateMachine.Instance != null && GameStateMachine.Instance.CurrentState != null)
        {
            Vector2 scrollValue = context.ReadValue<Vector2>();
            GameStateMachine.Instance.CurrentState.OnScroll(scrollValue.y);
        }
    }

    private void BindSlotInputs()
    {
        controls.Player.Slot0.performed += _ => GameStateMachine.Instance.CurrentState.OnSelectSlot(9);
        controls.Player.Slot1.performed += _ => GameStateMachine.Instance.CurrentState.OnSelectSlot(0);
        controls.Player.Slot2.performed += _ => GameStateMachine.Instance.CurrentState.OnSelectSlot(1);
        controls.Player.Slot3.performed += _ => GameStateMachine.Instance.CurrentState.OnSelectSlot(2);
        controls.Player.Slot4.performed += _ => GameStateMachine.Instance.CurrentState.OnSelectSlot(3);
        controls.Player.Slot5.performed += _ => GameStateMachine.Instance.CurrentState.OnSelectSlot(4);
        controls.Player.Slot6.performed += _ => GameStateMachine.Instance.CurrentState.OnSelectSlot(5);
        controls.Player.Slot7.performed += _ => GameStateMachine.Instance.CurrentState.OnSelectSlot(6);
        controls.Player.Slot8.performed += _ => GameStateMachine.Instance.CurrentState.OnSelectSlot(7);
        controls.Player.Slot9.performed += _ => GameStateMachine.Instance.CurrentState.OnSelectSlot(8);
    }

    private void UnbindSlotInputs()
    {
        controls.Player.Slot0.performed -= _ => GameStateMachine.Instance.CurrentState.OnSelectSlot(9);
        controls.Player.Slot1.performed -= _ => GameStateMachine.Instance.CurrentState.OnSelectSlot(0);
        controls.Player.Slot2.performed -= _ => GameStateMachine.Instance.CurrentState.OnSelectSlot(1);
        controls.Player.Slot3.performed -= _ => GameStateMachine.Instance.CurrentState.OnSelectSlot(2);
        controls.Player.Slot4.performed -= _ => GameStateMachine.Instance.CurrentState.OnSelectSlot(3);
        controls.Player.Slot5.performed -= _ => GameStateMachine.Instance.CurrentState.OnSelectSlot(4);
        controls.Player.Slot6.performed -= _ => GameStateMachine.Instance.CurrentState.OnSelectSlot(5);
        controls.Player.Slot7.performed -= _ => GameStateMachine.Instance.CurrentState.OnSelectSlot(6);
        controls.Player.Slot8.performed -= _ => GameStateMachine.Instance.CurrentState.OnSelectSlot(7);
        controls.Player.Slot9.performed -= _ => GameStateMachine.Instance.CurrentState.OnSelectSlot(8);
    }

    private void OnSlot0(InputAction.CallbackContext ctx) => ExecuteSlot(0);
    private void OnSlot1(InputAction.CallbackContext ctx) => ExecuteSlot(1);
    private void OnSlot2(InputAction.CallbackContext ctx) => ExecuteSlot(2);
    private void OnSlot3(InputAction.CallbackContext ctx) => ExecuteSlot(3);
    private void OnSlot4(InputAction.CallbackContext ctx) => ExecuteSlot(4);
    private void OnSlot5(InputAction.CallbackContext ctx) => ExecuteSlot(5);
    private void OnSlot6(InputAction.CallbackContext ctx) => ExecuteSlot(6);
    private void OnSlot7(InputAction.CallbackContext ctx) => ExecuteSlot(7);
    private void OnSlot8(InputAction.CallbackContext ctx) => ExecuteSlot(8);
    private void OnSlot9(InputAction.CallbackContext ctx) => ExecuteSlot(9);

    public bool IsShiftPressed => Keyboard.current != null && 
                                  (Keyboard.current.leftShiftKey.isPressed || 
                                   Keyboard.current.rightShiftKey.isPressed);


    private IEnumerator WaitAndBindInputs()
    {
        // รอจนกว่า GameStateMachine จะถูก Initialize
        while (GameStateMachine.Instance == null)
        {
            yield return null; 
        }

        Debug.Log("<color=cyan>[InputHandler]</color> GameStateMachine linked successfully.");

        //--- Bind Events ---//
        controls.Player.ToggleInventory.performed += OnToggleInventoryPerformed;
        controls.Player.UseItem.performed += OnUseItemPerformed;
        controls.Player.ScrollWheel.performed += OnScrollPerformed;
        
        BindSlotInputs();
        BindSkillInputs();
    }

    private void ExecuteSlot(int index)
    {
        if (GameStateMachine.Instance != null && GameStateMachine.Instance.CurrentState != null)
        {
            GameStateMachine.Instance.CurrentState.OnSelectSlot(index);
        }
    }

    private void BindSkillInputs()
    {
        Debug.Log("Bind skill");
        // สมมติว่าตั้งชื่อใน Input Action ว่า SkillA และ SkillB
        controls.Player.SkillA.performed += _ => GameStateMachine.Instance.CurrentState?.OnSkillAPressed();
        controls.Player.SkillB.performed += _ => GameStateMachine.Instance.CurrentState?.OnSkillBPressed();
    }

    private void UnbindSkillInputs()
    {
        controls.Player.SkillA.performed -= _ => GameStateMachine.Instance.CurrentState?.OnSkillAPressed();
        controls.Player.SkillB.performed -= _ => GameStateMachine.Instance.CurrentState?.OnSkillBPressed();
    }


}
