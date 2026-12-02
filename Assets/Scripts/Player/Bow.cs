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
        GameObject Arrow = Instantiate(prefab,new Vector3(entity.transform.position.x - 2f, entity.transform.position.y, entity.transform.position.z), Quaternion.identity);
        Rigidbody rb = Arrow.GetComponent<Rigidbody>();
        Arrow arrow = Arrow.GetComponent<Arrow>();
        arrow.statsRuntime = new(statsTemplate);
        rb.AddForce(entity.transform.forward * strength, ForceMode.Impulse);
        strength = 0f;
    }
}
