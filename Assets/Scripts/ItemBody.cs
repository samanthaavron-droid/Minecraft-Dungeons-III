using System.Collections;
using UnityEngine;

public class ItemBody : MonoBehaviour
{
    public StatsTemplate statsTemplate;
    [SerializeField] private Rigidbody rb;
    private bool attract;
    [HideInInspector] public GameObject player;
    [SerializeField] private float attractStrength = 20f;
    [SerializeField] private float pickUpDistance = 1f;
    [SerializeField] private float rotateSpeed = 10f;
    private float angle;
    void Start()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        if (attract)
            AttractToPlayer();

        if (player != null)
            AddToInventory();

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
    //void FixedUpdate()
    //{
    //    angle = (angle + rotateSpeed * Time.fixedDeltaTime) % 360f;

    //    rb.MoveRotation(Quaternion.Euler(90f, angle, 0f));

    //    if (rb.linearVelocity.magnitude > 0)
    //    {
    //        rb.linearVelocity = new Vector3();
    //    }
    //}
    private void AddToInventory()
    {
        if (Vector3.Distance(transform.position, player.transform.position) < pickUpDistance)
        {
            Inventory inv = player.GetComponent<Inventory>();
            if (inv.FreeSlots() == true)
            {
                inv.AddItem(statsTemplate);

                Destroy(gameObject);
            }
            else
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
