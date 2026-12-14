using TMPro;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    protected StatsRuntime statsRuntime;
<<<<<<< Updated upstream
    [SerializeField] protected StatsTemplate statsTemplate;
    //[SerializeField] TextMeshProUGUI damageTxt;
=======
    public StatsTemplate statsTemplate;
    public GameObject damageTxt;
>>>>>>> Stashed changes
    protected Entity entity;
    public Transform visual;

    public GameObject model;
    public Animator animator;
    protected virtual void Awake()
    {
        if (statsTemplate != null)
        {
            statsRuntime = new(statsTemplate);
        }
        entity = gameObject.GetComponentInParent<Entity>();
    }
    public virtual void Update()
    {
        if (statsRuntime == null)
            statsRuntime = new(statsTemplate);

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

        if (hits.Length > 0 && hits != null)
        {
            return hits;
        }
        return null;
    }
<<<<<<< Updated upstream
=======
    protected void Popup(Transform enemy, float damage)
    {
        Vector3 offset = new Vector3(enemy.position.x - 1f, enemy.position.y, enemy.position.z);
        GameObject text = Instantiate(damageTxt, offset, Quaternion.identity);
        
        TextMeshPro txt = text.GetComponent<TextMeshPro>();
        txt.text = damage.ToString();
        text.transform.rotation = Quaternion.Euler(60f, 0f, 0f);

        text.GetComponent<Disappeartxt>().text = damageTxt.GetComponent<TMP_Text>();
       
        
    }
>>>>>>> Stashed changes

    protected Collider BowAttack(LayerMask layerMask)
    {
        RaycastHit hit;
        if (Physics.Raycast(entity.transform.position, entity.transform.forward, out hit, statsRuntime.attackRadius, layerMask)) return hit.collider;
        return null;
    }
}
