using UnityEngine;

public class Arrow : MonoBehaviour
{
    [HideInInspector] public StatsRuntime statsRuntime;
    [HideInInspector] public Bow bow;
    private void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger) return;

        if (other.CompareTag(statsRuntime.layerMask))
        {
            other.gameObject.GetComponent<Entity>().TakeDamage(statsRuntime.damage);

            if (bow != null)
                bow.Popup(other.transform, statsRuntime.damage);

            Destroy(gameObject);
        }
        Destroy(gameObject);
    }
}
