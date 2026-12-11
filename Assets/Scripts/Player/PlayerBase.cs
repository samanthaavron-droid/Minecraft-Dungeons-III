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

    [SerializeField] private Weapon sword;
    [SerializeField] private Weapon bow;


    [SerializeField] private InputActionReference moveDir;
    [SerializeField] private InputActionReference jump;
    [SerializeField] private InputActionReference swordAttack;
    [SerializeField] private InputActionReference bowAttack;
    [SerializeField] private InputActionReference interact;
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
        if (statsRuntime == null) return;
        base.Update();
    }
    protected override void FixedUpdate()
    {
        if (statsRuntime == null) return;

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

    }
    private void AttackTrigger(InputAction.CallbackContext context)
    {
        if (inventory == null) return;

        if (currentSlot.itemInHands != null)
        {
            if (currentSlot.weapon == null) //if the item is not a weapon, use it when triggered
            {
                TakeDamage(-currentSlot.statsRuntime.heal);
                AddScore(currentSlot.statsRuntime.coins);
                inventory.DeleteItem(inventory.currentSlotN);
            }
            else //if it is a weapon, attack
            {
                currentSlot.weapon.Attack();
            }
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

        jump.action.performed += Jump;
        swordAttack.action.performed += SwordAttack;
        heal.action.performed += Heal;
    }
    private void OnDisable()
    {
        jump.action.performed -= Jump;
        swordAttack.action.performed -= SwordAttack;
        heal.action.performed -= Heal;

        moveDir.action.Disable();
        jump.action.Disable();
        swordAttack.action.Disable();
        bowAttack.action.Disable();
        heal.action.Disable();
    }
}
