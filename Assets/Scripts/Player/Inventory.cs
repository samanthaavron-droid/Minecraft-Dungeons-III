using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;
public class Inventory : MonoBehaviour
{
    [field: SerializeField] public List<InventorySlot> inventorySlots { get; private set; }
    public int currentSlotN { get; private set; }
    [SerializeField] private Transform canvasTransform;
    [SerializeField] public Transform arm;
    [SerializeField] private GameObject defaultIcon;

    [SerializeField] private InputAction slotNumber = new InputAction("SelectNumber", InputActionType.Button);
    [SerializeField] private InputActionReference drop;
    void Start()
    {
        //YOU CANNOT SELECT WEAPONS, sword is one button and bow is another button
    }
    private void UpdateSlot(int lastSlot) //selecting the slot in game
    {
        if (inventorySlots[lastSlot].itemInHands != null)
        {
            inventorySlots[lastSlot].itemInHands.SetActive(false);
        }
        if (inventorySlots[currentSlotN].itemInHands != null)
        {
            PrintItem(currentSlotN);
            //highlighting of the slot
        }
    }
    public void AddItem(StatsTemplate itemStats) //adding object to a free slot in inventory
    {
        if (inventorySlots[currentSlotN].statsRuntime == null) //checks if a current slot is free
        {
            inventorySlots[currentSlotN].statsRuntime = new(itemStats);
            inventorySlots[currentSlotN].statsTemplate = itemStats;
            PrintItem(currentSlotN);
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
        //if (inventorySlots[slot].icon == null) 
        //    inventorySlots[slot].icon = Instantiate(inventorySlots[slot].statsRuntime.icon, inventorySlots[slot].iconSlot.position, Quaternion.identity, canvasTransform);

        if (inventorySlots[slot].itemInHands == null)
        {
            inventorySlots[slot].itemInHands = Instantiate(inventorySlots[slot].statsRuntime.prefab, arm.position, arm.rotation * inventorySlots[slot].statsRuntime.prefab.transform.rotation, arm);
        } else
        {
            if (inventorySlots[slot].itemInHands.activeSelf == false)
                inventorySlots[slot].itemInHands.SetActive(true);
        }

        if (inventorySlots[slot].rb == null)
        {
            inventorySlots[slot].rb = inventorySlots[slot].itemInHands.GetComponent<Rigidbody>();
            inventorySlots[slot].rb.isKinematic = true;
        }

        if (inventorySlots[slot].collider == null)
        {
            inventorySlots[slot].collider = inventorySlots[slot].itemInHands.GetComponent<Collider>();
            inventorySlots[slot].collider.enabled = false;
        }

        if (inventorySlots[slot].weapon == null)
            inventorySlots[slot].weapon = inventorySlots[slot].itemInHands.GetComponent<Weapon>();

    }
    private void DropItem(InputAction.CallbackContext context)
    {
        if (inventorySlots[currentSlotN].itemInHands == null) return;

        inventorySlots[currentSlotN].rb.isKinematic = false;
        ItemBody curItem = inventorySlots[currentSlotN].itemInHands.AddComponent<ItemBody>();
        curItem.statsTemplate = inventorySlots[currentSlotN].statsTemplate; //assigning stats to the new objcet

        inventorySlots[currentSlotN].itemInHands.transform.localPosition = new Vector3(0f, 0f, 1f); //removes the object from inside the player

        inventorySlots[currentSlotN].rb.AddForce(transform.forward * 5f, ForceMode.Impulse); //throws the object away
        inventorySlots[currentSlotN].collider.enabled = true;

        curItem.player = this.gameObject; //tells the object who the player is

        inventorySlots[currentSlotN].itemInHands.transform.SetParent(null);

        if (inventorySlots[currentSlotN].icon != null) //removes the icon
            Destroy(inventorySlots[currentSlotN].icon);

        DeleteItem(currentSlotN);
    }
    public void DeleteItem(int slot)
    {
        if (inventorySlots[slot] != null)
        {
            if (inventorySlots[currentSlotN].icon != null) //removes the icon
                Destroy(inventorySlots[currentSlotN].icon);

            inventorySlots[slot].Clear();
            //there should be a default icon under the normal icon
        }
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
        int lastSlot = currentSlotN;

        int index = ctx.action.GetBindingIndexForControl(ctx.control);
        currentSlotN = index;

        Debug.Log("current slot:" +currentSlotN);
        UpdateSlot(lastSlot);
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
    public void Clear()
    {
        (statsTemplate, statsRuntime, icon, itemInHands, weapon, rb, collider) =
            (null, null, null, null, null, null, null);
    }
}