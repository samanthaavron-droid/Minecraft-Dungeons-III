using UnityEngine;

public class Fist : Weapon
{
    public override void Attack()
    {
        if (statsRuntime == null) return;
        if (statsRuntime.cooldown > 0) return;

        Collider hit = AttackCheck();

        if (hit != null)
        {
            Entity target = hit.GetComponentInParent<Entity>();
            if (target != null)
            {
                Popup(hit.transform, statsRuntime.damage);
                target.TakeDamage(statsRuntime.damage);
            }
        }

        statsRuntime.cooldown = statsRuntime.cooldownTimer;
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
}
