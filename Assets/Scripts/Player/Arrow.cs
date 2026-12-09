using UnityEngine;

public class Arrow : MonoBehaviour
{
    public StatsRuntime statsRuntime;

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.layer == LayerMask.GetMask(statsRuntime.layerMask))
        {
            collision.gameObject.GetComponent<Entity>().TakeDamage(statsRuntime.damage);

            Destroy(gameObject);
        }
        Destroy(gameObject);
    }
}
