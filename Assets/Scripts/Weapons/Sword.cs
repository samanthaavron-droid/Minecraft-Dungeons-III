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
                    Popup(hit.transform, statsRuntime.damage);
                    hit.GetComponent<Entity>().TakeDamage(statsRuntime.damage); // target is inside the arc
                }
            }
        }
        statsRuntime.cooldown = statsRuntime.cooldownTimer;
    }
    public override Collider AttackCheck()
    {
        Collider[] hits = OverlapCircleAllCheck(LayerMask.GetMask(statsRuntime.layerMask));

        if (hits.Length > 0)
        {
            return hits[0];
        }
        return null;
    }
}
