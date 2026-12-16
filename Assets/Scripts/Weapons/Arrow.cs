using UnityEngine;

public class Arrow : MonoBehaviour
{
    [HideInInspector] public StatsRuntime statsRuntime;
    [HideInInspector] public Bow bow;
    private void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger) return;

        if (statsRuntime != null && other.CompareTag(statsRuntime.layerMask))
        {
            Entity target = other.GetComponentInParent<Entity>();
            if (target != null)
            {
                target.TakeDamage(statsRuntime.damage);

                if (bow != null)
                    bow.Popup(other.transform, statsRuntime.damage);
            }
        }
        Destroy(gameObject);
    }
}
