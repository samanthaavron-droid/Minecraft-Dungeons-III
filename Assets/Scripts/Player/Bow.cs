using UnityEngine;
using UnityEngine.UIElements;

public class Bow : Weapon
{
    [SerializeField] private GameObject prefab;
    public float strength = 3f;
    PlayerBase player;
    float temporaryMaxSpeed;
    public override void Attack()
    {
       
    }
    protected override void Start()
    {
        base.Start();

        player = entity.gameObject.GetComponent<PlayerBase>();
    }

    public override void Update()
    {
        base.Update();

        if (player.IsAttackHeld() == true)
        {
            if (temporaryMaxSpeed == 0)
            {
                temporaryMaxSpeed = entity.GetStats.maxSpeed;
                entity.GetStats.maxSpeed = 0;
            }
        }
        else 
        { 
            if (temporaryMaxSpeed != 0)
            {
                entity.GetStats.maxSpeed = temporaryMaxSpeed;
                temporaryMaxSpeed = 0;
            }
        }
    }

    private void FireArrow()
    {
        GameObject Arrow = Instantiate(prefab, entity.transform.position, Quaternion.identity);
        Rigidbody rb = Arrow.GetComponent<Rigidbody>();

        rb.AddForce(entity.transform.forward * strength, ForceMode.Impulse);
    }
}
