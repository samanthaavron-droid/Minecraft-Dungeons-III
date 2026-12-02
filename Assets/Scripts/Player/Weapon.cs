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
}
