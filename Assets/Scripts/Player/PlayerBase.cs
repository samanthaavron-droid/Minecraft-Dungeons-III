using TMPro;
using UnityEditor.Timeline.Actions;
using UnityEngine;
using UnityEngine.InputSystem;
using static Unity.Collections.Unicode;

public class PlayerBase : Entity
{
    [SerializeField] private TextMeshProUGUI scoreText;
    private Inventory inventory;
    private InventorySlot currentSlot => inventory.inventorySlots[inventory.currentSlotN]; //access to current slot
    public bool IsAttackHeld() => bowAttack.action.IsPressed();

    public Weapon sword;
    public Weapon bow;


    [SerializeField] private InputActionReference moveDir;
    [SerializeField] private InputActionReference jump;
    [SerializeField] private InputActionReference swordAttack;
    [SerializeField] private InputActionReference bowAttack;
    [SerializeField] private InputActionReference interact;
    [SerializeField] private InputActionReference use;
    [SerializeField] private InputActionReference heal;
    protected void Awake()
    {
        inventory = GetComponent<Inventory>();
    }
    protected override void Start()
    {
        base.Start();
    }
    protected override void Update()
    {
        base.Update();

        if (bow != null)
            BowAttack(IsAttackHeld());
    }
    protected override void FixedUpdate()
    {
        base.FixedUpdate();

        Vector2 input = moveDir.action.ReadValue<Vector2>();
        Move(input);
    }
    private void Jump(InputAction.CallbackContext context)
    {
        Debug.Log("grounded: " + statsRuntime.isGrounded);
        if (statsRuntime.isGrounded == true)
        {
            rb.AddForce(Vector3.up * statsRuntime.jumpHeight, ForceMode.Impulse);
        }
    }
    private void SwordAttack(InputAction.CallbackContext context)
    {
        if (sword == null) return;

        //sword appearing in hands and then attacking, if there's an item then it dissapears
        //sword has a few different attacks
        
        sword.Attack();

        //sword dissapearing once the attack ends
    }
    private void BowAttack(bool hold)
    {
        //bow appearing in hands and dissapearing after the attack
    }
    private void Interact(InputAction.CallbackContext context)
    {
        //for objects in the world
    }
    private void Use(InputAction.CallbackContext context)
    {
        if (inventory == null) return;

        if (currentSlot.itemInHands != null)
        {
            //use the item
        }
    }
    private void Heal(InputAction.CallbackContext context)
    {
        //you have one potion that you use to heal
    }
    public void AddScore(int score)
    {
        statsRuntime.coins += score;

        if (scoreText != null)
        {
            scoreText.text = statsRuntime.coins.ToString("D3");
        }
    }
    protected override void Die()
    {
        //temporary script that exits the game upon death
        //gamestate variable = false
        Debug.Log("player died");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPaused = true;
#endif

    }
    private void OnEnable()
    {
        moveDir.action.Enable();
        jump.action.Enable();
        swordAttack.action.Enable();
        bowAttack.action.Enable();
        heal.action.Enable();
        interact.action.Enable();
        use.action.Enable();

        jump.action.performed += Jump;
        swordAttack.action.performed += SwordAttack;
        heal.action.performed += Heal;
        interact.action.performed += Interact;
        use.action.performed += Use;
    }
    private void OnDisable()
    {
        jump.action.canceled -= Jump;
        swordAttack.action.canceled -= SwordAttack;
        heal.action.canceled -= Heal;
        interact.action.canceled -= Interact;
        use.action.canceled -= Use;
        

        moveDir.action.Disable();
        jump.action.Disable();
        swordAttack.action.Disable();
        bowAttack.action.Disable();
        heal.action.Disable();
        interact.action.Disable();
        use.action.Disable();
    }
}
