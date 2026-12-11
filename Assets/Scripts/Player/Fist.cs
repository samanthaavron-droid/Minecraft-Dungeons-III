using UnityEngine;

public class Fist : Weapon
{
    public override void Attack()
    {
        Collider hit = AttackCheck();

        if (hit != null)
        {
            Entity target = hit.GetComponent<Entity>();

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
        Vector3 origin = transform.position;
        Vector3 direction = entity.transform.forward;

        if (Physics.Raycast(origin, direction, out RaycastHit hit, statsRuntime.attackRadius, LayerMask.GetMask(statsRuntime.layerMask)))
        {
            return hit.collider;
        }
        return null;
    }
}
