using UnityEngine;

public class Sword : Weapon
{
    
    public override void Attack()
    {
        OverlapCircleAllCheck(LayerMask.GetMask(statsRuntime.layerMask));

        statsRuntime.cooldown = statsRuntime.cooldownTimer;
    }

}
