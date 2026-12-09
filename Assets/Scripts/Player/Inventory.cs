using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;
public class Inventory : MonoBehaviour
{
    private PlayerBase player;
    public List<InventorySlot> inventorySlots;
    private int currentSlot;
    public int getCurrentSlot { get { return currentSlot; } }
    [SerializeField] private Transform canvasTransform;
    [SerializeField] public Transform arm;


    [SerializeField] private InputAction slotNumber = new InputAction("SelectNumber", InputActionType.Button);
    [SerializeField] private InputActionReference drop;
    void Start()
    {
        player = GetComponent<PlayerBase>();
    }
    private void HighlightCurrentSlot() //making current slot visible
    {
        if (inventorySlots[currentSlot] != null)
        {
            //Highlighting code
        }
    }
    public void AddItem(StatsTemplate itemStats) //adding object to a free slot in inventory
    {
        if (inventorySlots[currentSlot].statsRuntime == null) //checks if a current slot is free
        {
            inventorySlots[currentSlot].statsRuntime = new(itemStats);
            inventorySlots[currentSlot].statsTemplate = itemStats;
            PrintItem(currentSlot);
        } else //checks which slot is free (one must be or this method wouldn't be called
        {
            for (int i = 0; i < inventorySlots.Count; i++)
            {
                if (inventorySlots[i].statsRuntime == null)
                {
                    inventorySlots[i].statsRuntime = new(itemStats);
                    inventorySlots[i].statsTemplate = itemStats;
                    PrintItem(i);
                }
            }
        }
    }
    private void PrintItem(int slot) //prints an icon when an obejct is added to the inventory
    {
        if (inventorySlots[slot].statsRuntime.prefab == null) //failsafe //inventorySlots[slot].statsRuntime.icon == null || 
        {
            Debug.Log("No prefab of inventory icon for an item"); 
            return;
        } 
        
        //spawning icon and item in hands
        //inventorySlots[slot].icon = Instantiate(inventorySlots[slot].statsRuntime.icon, inventorySlots[slot].iconSlot.position, Quaternion.identity, canvasTransform);
        inventorySlots[slot].itemInHands = Instantiate(inventorySlots[slot].statsRuntime.prefab, arm.position, arm.rotation * inventorySlots[slot].statsRuntime.prefab.transform.rotation, arm);

        inventorySlots[slot].rb = inventorySlots[slot].itemInHands.GetComponent<Rigidbody>();
        inventorySlots[slot].rb.isKinematic = true;

        inventorySlots[slot].collider = inventorySlots[slot].itemInHands.GetComponent<Collider>();
        inventorySlots[slot].collider.enabled = false;

        inventorySlots[slot].weapon = inventorySlots[slot].itemInHands.GetComponent<Weapon>();

    }
    private void DropItem(InputAction.CallbackContext context)
    {
        if (inventorySlots[currentSlot].itemInHands == null) return;

        inventorySlots[currentSlot].rb.isKinematic = false;
        inventorySlots[currentSlot].itemInHands.AddComponent<ItemBody>();
        inventorySlots[currentSlot].itemInHands.GetComponent<ItemBody>().statsTemplate = inventorySlots[currentSlot].statsTemplate;

        inventorySlots[currentSlot].itemInHands.transform.localPosition = new Vector3(0f, 0f, 1f);

        inventorySlots[currentSlot].rb.AddForce(transform.forward * 5f, ForceMode.Impulse);
        inventorySlots[currentSlot].collider.enabled = true;

        inventorySlots[currentSlot].itemInHands.transform.SetParent(null);

        inventorySlots[currentSlot].itemInHands.GetComponent<ItemBody>().player = this.gameObject;
        inventorySlots[currentSlot].itemInHands = null;
        inventorySlots[currentSlot].statsRuntime = null;
        inventorySlots[currentSlot].statsTemplate = null;
        inventorySlots[currentSlot].rb = null;
        inventorySlots[currentSlot].collider = null;

        //if (inventorySlots[slot].icon != null) //removes the icon
        //{
        //    Destroy(inventorySlots[slot].icon); //should be returned when we have interface/icons
        //}
    }

    public bool FreeSlots() //Returns true if there are free slots
    {
        for (int i = 0; i < inventorySlots.Count; i++)
        {
            if (inventorySlots[i].statsRuntime == null)
            {
                return true;
            }
        }
        return false;
    }
    void OnSelect(InputAction.CallbackContext ctx) //controls for choosing inventory slot
    {
        int index = ctx.action.GetBindingIndexForControl(ctx.control);
        currentSlot = index;
    }



    private void OnEnable()
    {
        slotNumber.Enable();
        drop.action.Enable();

        slotNumber.performed += OnSelect;
        drop.action.performed += DropItem;
    }
    private void OnDisable()
    {
        slotNumber.Disable();
        drop.action.Disable();

        slotNumber.canceled -= OnSelect;
        drop.action.canceled -= DropItem;
    }
}
[System.Serializable]
public class InventorySlot
{
    public StatsTemplate statsTemplate;
    public StatsRuntime statsRuntime;
    public Transform iconSlot;
    public GameObject icon;
    public GameObject itemInHands;
    public Weapon weapon;
    public Rigidbody rb;
    public Collider collider;
}