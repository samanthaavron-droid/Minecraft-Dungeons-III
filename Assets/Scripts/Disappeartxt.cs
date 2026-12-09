using System.Collections;
using TMPro;
using UnityEngine;


public class Disappeartxt : MonoBehaviour
{
    private TMP_Text text;
    private float lifetime = 1f;
    private float riseSpeed = 1.5f;
    private float timer;

    public void Init(string value) => text.text = value;
    
    void Start()
    {
        StartCoroutine(Timer());
    }

    private IEnumerator Timer()
    {
        yield return new WaitForSeconds(3f);
        Destroy(gameObject);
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
