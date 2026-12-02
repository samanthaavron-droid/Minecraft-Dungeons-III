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
    public bool isWeapon;
    public string layerMask;
    [Header("Item")]
    public float heal;
    public int coins;
    public string itemName;
    public GameObject prefab;
    public GameObject icon;
}
