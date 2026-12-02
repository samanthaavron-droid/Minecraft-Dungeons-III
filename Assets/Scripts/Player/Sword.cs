using UnityEngine;

public class Sword : Weapon
{
    
    public override void Attack()
    {
        OverlapCircleAllCheck(LayerMask.GetMask("Entity"));

        statsRuntime.cooldown = statsRuntime.cooldownTimer;
        Debug.Log("I attacked");
    }

}
