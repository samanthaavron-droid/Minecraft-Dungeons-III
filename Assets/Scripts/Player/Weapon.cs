using TMPro;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    protected StatsRuntime statsRuntime;
    [SerializeField] protected StatsTemplate statsTemplate;
    //[SerializeField] TextMeshProUGUI damageTxt;
    protected Entity entity;
    public Transform visual;

    protected virtual void Start()
    {
        if (statsTemplate != null)
        {
            statsRuntime = new(statsTemplate);
        }
        entity = gameObject.GetComponentInParent<Entity>();
    }
    public virtual void Update()
    {
        if( statsRuntime.cooldown > 0)
        {
            statsRuntime.cooldown -= Time.deltaTime;
        }
    }
    public virtual void Attack()
    {
        if (statsRuntime == null) return;
        
        if (statsRuntime.cooldown > 0)
        {
            return;
        }
    }
    public virtual Collider AttackCheck()
    {
        return null;
    }
    protected Collider[] OverlapCircleAllCheck(LayerMask layerMask)
    {

        Collider[] hits = Physics.OverlapSphere(transform.position, statsRuntime.attackRadius, layerMask);

        if (hits.Length > 0 || hits != null)
        {
            return hits;
        }
        return null;
    }

    protected Collider BowAttack(LayerMask layerMask)
    {
        RaycastHit hit;
        if (Physics.Raycast(entity.transform.position, entity.transform.forward, out hit, statsRuntime.attackRadius, layerMask)) return hit.collider;
        return null;
    }
}
