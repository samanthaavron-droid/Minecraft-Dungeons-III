using TMPro;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    protected StatsRuntime statsRuntime;
    [SerializeField] private StatsTemplate statsTemplate;
    //[SerializeField] TextMeshProUGUI damageTxt;
    protected Entity entity;


    private void Start()
    {
        if (statsTemplate != null)
        {
            statsRuntime = new(statsTemplate);
        }
        entity = gameObject.GetComponentInParent<Entity>();
    }
    public void Update()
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

    public virtual void Melee()
    {
        
    }

    protected Collider[] OverlapCircleAllCheck(LayerMask layerMask)
    {

        Collider[] hits = Physics.OverlapSphere(transform.position, statsRuntime.attackRadius, layerMask);

        if (hits.Length > 0)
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
        //Collider hit = Physics.Raycast(entity.transform.position, entity.transform.forward, statsRuntime.attackRadius, layerMask);
    }
}
