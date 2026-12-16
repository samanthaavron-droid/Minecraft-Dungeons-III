using UnityEngine;
using UnityEngine.UI;
[CreateAssetMenu(fileName = "StatsTemplate", menuName = "Scriptable Objects/Stats Template")]

public class StatsTemplate : ScriptableObject
{
    [Header("Entity stats")]
    public float hp;
    public float maxSpeed;
    public float jumpHeight;
    public float rollLength;
    public float rollDur; //equals to rolling animation lengths
    public float scanRadius;
    public float goForAttackRadius;
    public float acceleration;
    public float deceleration;
    [Header("Weapon stats")]
    public float damage;
    public float attackRadius;
    public float cooldown;
    public string layerMask;
    [Header("Item")]
    public float heal;
    public string itemName;
    public GameObject prefab;
    public GameObject icon;
}
