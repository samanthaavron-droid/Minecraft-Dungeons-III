using UnityEngine;

public class Arrow : MonoBehaviour
{
    public StatsRuntime statsRuntime;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(statsRuntime.layerMask))
        {
            other.gameObject.GetComponent<Entity>().TakeDamage(statsRuntime.damage);

            Destroy(gameObject);
        }
        Destroy(gameObject);
    }
}
