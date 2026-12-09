using TMPro;
using UnityEngine;

public class Sword : Weapon
{
    
    public override void Attack()
    {
        Collider[] hits = OverlapCircleAllCheck(LayerMask.GetMask(statsRuntime.layerMask));

        if (hits.Length > 0)
        {
            foreach (Collider hit in hits)
            {
                
                Vector2 toTarget = hit.transform.position - transform.position;

                if (Vector2.Angle(entity.transform.forward, toTarget) <= 100 / 2f)
                {
                    hit.GetComponent<Entity>().TakeDamage(statsRuntime.damage);// target is inside the arc
                    Debug.Log("Player did Damage");
                    damageTxt.text = statsRuntime.damage.ToString();
                }
            }
        }

        statsRuntime.cooldown = statsRuntime.cooldownTimer;

    }

}
