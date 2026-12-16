using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerBase : Entity
{
    private Animator animator;
    private Inventory inventory;
    private InventorySlot currentSlot => inventory.inventorySlots[inventory.currentSlotN]; //access to current slot
    public bool IsAttackHeld() => bowAttack.action.IsPressed();

    public Weapon sword;
    public Weapon bow;

    [HideInInspector] public bool inHands {  get; set; }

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
        animator = GetComponent<Animator>();

        sword = SpawnWeapon(sword); 
        bow = SpawnWeapon(bow);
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

        if (!sword.model.activeSelf)
        {
            sword.model.SetActive(true);
            inHands = true;
            inventory.RemoveItemFromHands();
        }


        if (sword.statsRuntime == null || sword.statsRuntime.cooldown > 0)
            return;

        sword.Attack();

        if (animator != null)
        {
            animator.ResetTrigger("Attack");
            animator.SetTrigger("Attack");
        }
    }
    private void BowAttack(bool hold)
    {
        if (bow == null) return;

        if (hold && sword != null)
        {
            sword.model.SetActive(false);
            inHands = true;
            inventory.RemoveItemFromHands();
        }

        bow.model.SetActive(hold); // visible only while the attack button is held
    }
    public void RemoveWeaponFromHands()
    {
        if (sword != null) sword.model.SetActive(false);
        if (bow != null) bow.model.SetActive(false);
        inHands = false;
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
    private Weapon SpawnWeapon(Weapon weapon)
    {
        if (weapon == null || weapon.statsTemplate == null || weapon.statsTemplate.prefab == null
            || inventory == null || inventory.arm == null)
        {
            Debug.LogWarning(name + ": weapon not spawned, check Inspector references");
            return null;
        }

        GameObject w = Instantiate(weapon.statsTemplate.prefab, inventory.arm.position, inventory.arm.rotation * weapon.statsTemplate.prefab.transform.rotation, inventory.arm);

        Weapon spawned = w.GetComponent<Weapon>();
        if (spawned == null)
        {
            Debug.LogWarning(w.name + " prefab has no Weapon component");
            Destroy(w);
            return null;
        }
        spawned.model = w;
        w.SetActive(false);
        return spawned;
    }
    protected override void Die()
    {
        //temporary script that exits the game upon death
        //gamestate variable = false
        Debug.Log("player died");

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
        jump.action.performed -= Jump;
        swordAttack.action.performed -= SwordAttack;
        heal.action.performed -= Heal;
        interact.action.performed -= Interact;
        use.action.performed -= Use;
        

        moveDir.action.Disable();
        jump.action.Disable();
        swordAttack.action.Disable();
        bowAttack.action.Disable();
        heal.action.Disable();
        interact.action.Disable();
        use.action.Disable();
    }
}
