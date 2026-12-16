using System.Collections;
using UnityEngine;

public class Bow : Weapon
{
    [SerializeField] private GameObject prefab;
    private float strength;
    [SerializeField] private float strengthPerSecond;
    private PlayerBase player;
    float temporaryMaxSpeed;
    private bool isAttackReleased;
    [HideInInspector] public bool isHeld;
    public override void Attack() //for enemies
    {
        if (statsRuntime == null) return;
        if (statsRuntime.cooldown > 0) return;
        if (player != null) return;

        isHeld = true;

        BowString();
        StartCoroutine(Timer());

        statsRuntime.cooldown = statsRuntime.cooldownTimer;
    }
    private IEnumerator Timer()
    {
        yield return new WaitForSeconds(1f);
        isHeld = false;
        BowString();
    }
    protected override void Awake()
    {
        base.Awake();

        if (entity != null)
            player = entity.GetComponent<PlayerBase>();
    }

    public override void Update()
    {
        base.Update();

        if (player != null)
        {
            isHeld = player.IsAttackHeld();
        }

        BowString();
    }
    private void BowString()
    {
        if (entity == null || entity.GetStats == null) return;

        if (isHeld == true)
        {
            strength = Mathf.Min(strength + strengthPerSecond * Time.deltaTime, 3f);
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

            if (isAttackReleased == true)
            {
                FireArrow();
            }
        }
    }
    public override Collider AttackCheck()
    {
        Collider[] hits = OverlapCircleAllCheck(LayerMask.GetMask(statsRuntime.layerMask));

        if (hits == null || hits.Length == 0) return null;

        foreach (var hit in hits)
        {
            if (Physics.Raycast(entity.transform.position, hit.transform.position - entity.transform.position, statsRuntime.attackRadius, LayerMask.GetMask(statsRuntime.layerMask)))
            {
                return hit;
            }
        }
        return null;
    }

    private void FireArrow()
    {
        isAttackReleased = false;
        if (prefab == null || statsTemplate == null) return;

        Vector3 offset = entity.transform.TransformPoint(new Vector3(0, 0, 1f));

        GameObject arrowObject = Instantiate(prefab, offset, entity.transform.rotation * Quaternion.Euler(90, 0, 0));
        Rigidbody rb = arrowObject.GetComponent<Rigidbody>();
        Arrow arrow = arrowObject.GetComponent<Arrow>();
        arrow.bow = this;

        arrow.statsRuntime = new(statsTemplate);
        rb.AddForce(entity.transform.forward * strength, ForceMode.Impulse);
        strength = 0f;

        Debug.Log("arrow fired at: " + statsRuntime.layerMask);
    }
    private void OnDisable()
    {
        if (player == null) return; 

        isHeld = false;
        BowString(); // fires the arrow and restores walk speed
    }
}
