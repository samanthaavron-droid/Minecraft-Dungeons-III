using UnityEngine;

public class ItemBody : MonoBehaviour
{
    [SerializeField] private StatsTemplate statsTemplate;
    private Rigidbody rb;
    private bool attract;
    private GameObject player;
    [SerializeField] private float attractStrength;
    void Start()
    {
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
