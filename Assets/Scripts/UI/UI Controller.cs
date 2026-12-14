using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public static UIController instance;
    [SerializeField] private TextMeshProUGUI scoreText;
    private int coins;

    void Awake()
    {
        instance = this;
    }
    void Update()
    {
        
    }
    public void AddScroe(int score)
    {
        coins += score;

        if (scoreText != null)
        {
            scoreText.text = coins.ToString("D3");
        }
    }
    public void HpUpdate(Image healthbar, StatsRuntime stats)
    {
        if (healthbar != null || stats != null)
        {
            healthbar.fillAmount = stats.hp / stats.maxhp;
        }
    }
    public void InventorySlotUpdate()
    {

    }
}
