using UnityEngine;

public class Sword : Weapon
{
    public override void Attack()
    {
        if (statsRuntime == null || entity == null) return;
        if (statsRuntime.cooldown > 0) return;

        Collider[] hits = OverlapCircleAllCheck(LayerMask.GetMask(statsRuntime.layerMask));

        if (hits != null && hits.Length > 0)
        {
            foreach (Collider hit in hits)
            {
                Entity target = hit.GetComponentInParent<Entity>();
                if (target == null) continue;

                Vector3 toTarget = hit.transform.position - transform.position;

                if (Vector3.Angle(entity.transform.forward, toTarget) <= 50)
                {
                    target.TakeDamage(statsRuntime.damage); // target is inside the arc
                    Popup(hit.transform, statsRuntime.damage);
                }
            }
        }
        statsRuntime.cooldown = statsRuntime.cooldownTimer;
    }
    public override Collider AttackCheck()
    {
        Collider[] hits = OverlapCircleAllCheck(LayerMask.GetMask(statsRuntime.layerMask));

        if (hits != null && hits.Length > 0)
        {
            return hits[0];
        }
        return null;
    }
    [ContextMenu("Disspaer")]
    public void Dissapear()
    {
        gameObject.SetActive(false);
    }
}
