using UnityEngine;
using UnityEngine.UI;
[CreateAssetMenu(fileName = "StatsTemplate", menuName = "Scriptable Objects/Stats Template")]

public class StatsTemplate : ScriptableObject
{
    [Header("Entity stats")]
    public float hp;
    public float maxSpeed;
    public float jumpHeight;
    public float scanRadius;
    public float goForAttackRadius;
    public float acceleration;
    public float deceleration;
    [Header("Weapon stats")]
    public float damage;
    public float attackRadius;
    public bool canMove;
    public float cooldown;
    public string layerMask;
    public Weapon weapon;
    [Header("Item")]
    public float heal;
    public int coins;
    public string itemName;
    public GameObject prefab;
    public GameObject icon;
}
