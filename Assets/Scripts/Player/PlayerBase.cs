using TMPro;
using UnityEditor.Timeline.Actions;
using UnityEngine;
using UnityEngine.InputSystem;
using static Unity.Collections.Unicode;

public class PlayerBase : Entity
{
    [SerializeField] private TextMeshProUGUI scoreText;

    [SerializeField] private InputActionReference moveDir;
    [SerializeField] private InputActionReference jump;
    [SerializeField] private InputActionReference attack;
    [SerializeField] private InputActionReference heal;
    private bool isHeld;
    protected override void Update()
    {
        if (statsRuntime == null) return;
        base.Update();

        var a = attack.action;
        Debug.Log($"{a.name} | type: {a.type} | expects: {a.expectedControlType} | " +
                  $"active: {a.activeControl?.path} | pressed: {a.IsPressed()}");
    }
    public bool IsAttackHeld() => attack.action.IsPressed();
    protected override void FixedUpdate()
    {
        if (statsRuntime == null) return;

        base.FixedUpdate();

        Vector2 input = moveDir.action.ReadValue<Vector2>();
        Move(input);
    }
    private void Jump(InputAction.CallbackContext context)
    {
        if (statsRuntime.isGrounded == true)
        {
            rb.AddForce(Vector3.up * statsRuntime.jumpHeight, ForceMode.Impulse);
        }
    }
    public void AddScore(int score)
    {
        statsRuntime.coins += score;

        if (scoreText != null)
        {
            scoreText.text = statsRuntime.coins.ToString("D3");
        }
    }
    private void AttackTrigger(InputAction.CallbackContext context)
    {
        if (inventory.inventorySlots[inventory.getCurrentSlot].weapon == null) return;

        inventory.inventorySlots[inventory.getCurrentSlot].weapon.Attack();
    }
    private void Heal(InputAction.CallbackContext context)
    {
        if (statsRuntime == null || statsRuntime.cooldownTimer > 0) return;

        TakeDamage(-statsRuntime.heal);

        statsRuntime.cooldownTimer = statsRuntime.cooldown;
    }
    protected override void Die()
    {
        //temporary script that exits the game upon death
        //gamestate variable = false
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }


    private void OnEnable()
    {
        moveDir.action.Enable();
        jump.action.Enable();
        attack.action.Enable();
        heal.action.Enable();

        jump.action.performed += Jump;
        attack.action.performed += AttackTrigger;
        heal.action.performed += Heal;

        attack.action.started += _ => isHeld = true;
        attack.action.canceled += _ => isHeld = false;
    }
    private void OnDisable()
    {
        moveDir.action.Disable();
        jump.action.Disable();
        heal.action.Disable();

        jump.action.canceled -= Jump;
        attack.action.canceled -= AttackTrigger;
        heal.action.canceled -= Heal;
    }
}
