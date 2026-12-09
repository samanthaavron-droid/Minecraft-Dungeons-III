using System.Collections;
using UnityEngine;

public class ItemBody : MonoBehaviour
{
    public StatsTemplate statsTemplate;
    [SerializeField] private Rigidbody rb;
    private bool attract;
    private GameObject player;
    [SerializeField] private float attractStrength = 20f;
    void Start()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        if (attract)
            AttractToPlayer();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            rb.useGravity = false;
            player = other.gameObject;
            attract = true;
        }
    }
    private void AddToInventory()
    {
        if (Vector3.Distance(transform.position, player.transform.position) < 1f)
        {

        } 
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Inventory inv = collision.gameObject.GetComponent<Inventory>();
            if (inv.FreeSlots() == true)
            {
                inv.AddItem(statsTemplate);

                Destroy(gameObject);
            } else
            {
                attract = false;
                rb.useGravity = true;
            }            
        }
    }
    private void AttractToPlayer()
    {
        Vector3 direction = (player.transform.position - transform.position).normalized;
        rb.AddForce(direction * attractStrength, ForceMode.Force);
    }
}
