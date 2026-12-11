using System.Collections;
using TMPro;
using UnityEngine;


public class Disappeartxt : MonoBehaviour
{
    public TMP_Text text;
    private float lifetime = 5f;
    private float riseSpeed = 1.5f;
    private float timer;

    
    void Start()
    {
        Color c = text.color;
        c.a = 1f;

        text.color = c;
    }


     void Update()
    {
        timer += Time.deltaTime;
        transform.position += Vector3.up * riseSpeed * Time.deltaTime;

        Color c = text.color;
        c.a = 1f - timer / lifetime;

        text.color = c;
        if (timer >= lifetime) Destroy(gameObject);
    }
}
