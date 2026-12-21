using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public sealed class PlayerHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 100;
    [SerializeField] private Text healthText;
    [SerializeField] private string healthFormat = "HP : {0}";
    [SerializeField] private GameObject gameOverText;
    [SerializeField] private GameObject gameClearText;
    [SerializeField] private Behaviour[] controlsToDisable = new Behaviour[0];
    [SerializeField] private UnityEvent onDeath = new UnityEvent();

    private int currentHealth;

    public bool IsAlive => currentHealth > 0;

    private void Awake()
    {
        currentHealth = maxHealth;
        RefreshHealthText();
        if (gameOverText != null)
        {
            gameOverText.SetActive(false);
        }
        if (gameClearText != null)
        {
            gameClearText.SetActive(false);
        }
    }

    public void TakeDamage(int damage)
    {
        if (!IsAlive || damage <= 0)
        {
            return;
        }

        currentHealth = Mathf.Max(0, currentHealth - damage);
        RefreshHealthText();
        if (IsAlive)
        {
            return;
        }

        onDeath.Invoke();
    }

    public void SetHudFont(Font font)
    {
        healthText.font = font;
    }

    public void FinishGame(bool isFailure)
    {
        // 게임이 끝나면 플레이어 조작과 조준점을 끈다.
        foreach (Behaviour control in controlsToDisable)
        {
            if (control != null)
            {
                control.enabled = false;
            }
        }

        if (gameOverText != null)
        {
            gameOverText.SetActive(isFailure);
        }
        if (gameClearText != null)
        {
            gameClearText.SetActive(!isFailure);
        }
    }

    private void RefreshHealthText()
    {
        healthText.text = string.Format(healthFormat, currentHealth, maxHealth);
    }
}
