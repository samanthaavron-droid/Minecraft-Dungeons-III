using UnityEngine;
using UnityEngine.UIElements;

public class Bow : Weapon
{
    [SerializeField] private GameObject prefab;
    public float strength;
    public float strengthPerSecond;
    PlayerBase player;
    float temporaryMaxSpeed;
    private bool isAttackReleased;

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
            strength += strengthPerSecond * Time.deltaTime;
            if (temporaryMaxSpeed == 0)
            {
                temporaryMaxSpeed = entity.GetStats.maxSpeed;
                entity.GetStats.maxSpeed = 0;
                isAttackReleased = true;
            }
        }
        else 
        { 
            if (temporaryMaxSpeed != 0)
            {
                entity.GetStats.maxSpeed = temporaryMaxSpeed;
                temporaryMaxSpeed = 0;
            }

            if(isAttackReleased == true)
            {
                FireArrow();
            }
        }
    }

    private void FireArrow()
    {
        isAttackReleased = false;
        GameObject arrowObject = Instantiate(prefab, entity.inventory.arm.transform.position, entity.transform.rotation * Quaternion.Euler(90, 0, 0));
        Rigidbody rb = arrowObject.GetComponent<Rigidbody>();
        Arrow arrow = arrowObject.GetComponent<Arrow>();
        arrow.statsRuntime = new(statsTemplate);
        rb.AddForce(entity.transform.forward * strength, ForceMode.Impulse);
        strength = 0f;
    }
}
