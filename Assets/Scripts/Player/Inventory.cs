using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;
public class Inventory : MonoBehaviour
{
    private PlayerBase player;
    private List<InventorySlot> inventorySlots;
    private int currentSlot;
    [SerializeField] private Transform canvasTransform;

    [SerializeField] private InputAction slotNumber = new InputAction("SelectNumber", InputActionType.Button);
    [SerializeField] private Transform arm;
    void Start()
    {
        player = GetComponent<PlayerBase>();
        inventorySlots = new();

        for (int i = 0; i < 3; i++) //assigning empty slots
        {
            InventorySlot slot = new();
            slot.slotNumber = i;
            inventorySlots.Add(slot);
        }
    }

    void Update()
    {

    }
    private void HighlightCurrentSlot() //making current slot visible
    {
        InventorySlot current = inventorySlots.Find(e => e.slotNumber == currentSlot);

        if (current != null)
        {
            //Highlighting code
        }
    }
    public void AddItem(StatsTemplate itemStats) //adding object to a free slot in inventory
    {
        if (inventorySlots[currentSlot].statsRuntime == null) //checks if a current slot is free
        {
            inventorySlots[currentSlot].statsRuntime = new(itemStats);
            PrintItem(currentSlot);
        } else //checks which slot is free (one must be or this method wouldn't be called
        {
            for (int i = 0; i < inventorySlots.Count; i++)
            {
                if (inventorySlots[i].statsRuntime == null)
                {
                    inventorySlots[i].statsRuntime = new(itemStats);
                    PrintItem(i);
                }
            }
        }
    }
    private void PrintItem(int slot) //prints an icon when an obejct is added to the inventory
    {
        if (inventorySlots[slot].icon != null) //removes the icon before placing a new one
        {
            Destroy(inventorySlots[slot].icon);
        }
        if (inventorySlots[slot].itemInHands != null) //removes the obejct in hand before placing a new one
        {
            Destroy(inventorySlots[slot].itemInHands);
        }

        if (inventorySlots[slot].statsRuntime.icon == null || inventorySlots[slot].statsRuntime.prefab == null) //failsafe
        {
            Debug.Log("No prefab of inventory icon for an item"); 
            return;
        } 
        
        //spawning icon and item in hands
        inventorySlots[slot].icon = Instantiate(inventorySlots[slot].statsRuntime.icon, inventorySlots[slot].iconSlot.position, Quaternion.identity, canvasTransform);
        inventorySlots[slot].itemInHands = Instantiate(inventorySlots[slot].statsRuntime.prefab, arm.position, Quaternion.identity, arm);
    }
    public bool FreeSlots() //Returns true if there are free slots
    {
        for (int i = 0; i < inventorySlots.Count; i++)
        {
            if (inventorySlots[i].statsRuntime == null)
            {
                return true;
            }
            else
            {
                return false;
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

        slotNumber.performed += OnSelect;
    }
    private void OnDisable()
    {
        slotNumber.Disable();

        slotNumber.canceled -= OnSelect;
    }
}
[System.Serializable]
public class InventorySlot
{
    public int slotNumber;
    public StatsRuntime statsRuntime;
    public Transform iconSlot;
    public GameObject icon;
    public GameObject itemInHands;
}