using System.Collections;
using UnityEngine;

public class ItemBody : MonoBehaviour
{
    public StatsTemplate statsTemplate;
    private Rigidbody rb;
    private bool attract;
    [HideInInspector] public GameObject player;
    [SerializeField] private Transform visual;
    [SerializeField] private float attractStrength = 20f;
    [SerializeField] private float pickUpDistance = 1.5f;
    [SerializeField] private float rotateSpeed = 45f;
    private float angle;
    private bool collected;
    Inventory inv = new();
    void Start()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        if (visual == null)
        {
            Weapon weapon = GetComponent<Weapon>();
            if (weapon != null)
            {
                visual = weapon.visual;
            }
        }
    }
    void Update()
    {
        if (attract)
            AttractToPlayer();

        if (player != null)
            AddToInventory();

        if (visual != null)
            visual.Rotate(0f, rotateSpeed * Time.deltaTime, 0f, Space.World);
    }
    private void AddToInventory()
    {
        if (collected) return;

        if (Vector3.Distance(transform.position, player.transform.position) >= pickUpDistance)
            return;

        if (inv == null)
            inv = player.GetComponentInParent<Inventory>();

        if (inv == null)
        {
            return;
        }

        if (inv.FreeSlots())
        {
            collected = true;
            inv.AddItem(statsTemplate);
            Destroy(gameObject);
        }
        else
        {
            attract = false;
            rb.useGravity = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected || !other.CompareTag("Player")) return;

        rb.useGravity = false;
        player = other.gameObject;
        attract = true;
    }
    private void AttractToPlayer()
    {
        Vector3 direction = (player.transform.position - transform.position).normalized;
        rb.AddForce(direction * attractStrength, ForceMode.Force);
    }
}