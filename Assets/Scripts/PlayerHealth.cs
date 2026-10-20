using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Vitality Settings")]
    [SerializeField] private int maxHealth = 200;
    [SerializeField] private float invincibilityDuration = 0.5f;

    [Header("Visual UI Links")]
    [SerializeField] private Image healthBarFill;
    [SerializeField] private Image damageFlashOverlay;
    [SerializeField] private float flashSpeed = 5f;
    [SerializeField] private Color flashColor = new Color(1f, 0f, 0f, 0.4f);

    [Header("Interface Links")]
    [SerializeField] private GameObject gameOverPanel;

    private int currentHealth;
    private bool isInvincible = false;
    private bool isDead = false;
    private bool damaged = false;

    void Start()
    {
        // Enforces health pool scale at runtime bypass
        maxHealth = 600;
        currentHealth = maxHealth;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        UpdateHealthUIElements();
        Debug.Log("PlayerHealth: Vitality engine initialized at " + currentHealth + "/" + maxHealth + " HP.");
    }

    void Update()
    {
        if (isDead) return;

        // Processess fullscreen red damage flash screen overlays smoothly
        if (damaged)
        {
            if (damageFlashOverlay != null)
            {
                damageFlashOverlay.color = flashColor;
            }
            damaged = false;
        }
        else
        {
            if (damageFlashOverlay != null)
            {
                damageFlashOverlay.color = Color.Lerp(damageFlashOverlay.color, Color.clear, flashSpeed * Time.deltaTime);
            }
        }
    }

    public bool IsDead()
    {
        return isDead;
    }

    public void TakeDamage(int incomingDamage)
    {
        if (isDead || isInvincible) return;

        currentHealth -= incomingDamage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        damaged = true;

        Debug.Log("PlayerHealth: Damage received. Current HP is " + currentHealth);

        UpdateHealthUIElements();

        if (currentHealth <= 0)
        {
            ExecutePlayerDeath();
        }
        else
        {
            StartCoroutine(ActivateInvincibilityFrames());
        }
    }

    private void UpdateHealthUIElements()
    {
        // Updates green health bar percentage values safely
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = (float)currentHealth / maxHealth;
        }
    }

    private IEnumerator ActivateInvincibilityFrames()
    {
        isInvincible = true;
        yield return new WaitForSeconds(invincibilityDuration);
        isInvincible = false;
    }

    private void ExecutePlayerDeath()
    {
        isDead = true;
        Debug.Log("PlayerHealth: Health depleted. Triggering game over sequences.");

        PlayerController controller = GetComponent<PlayerController>();
        if (controller != null)
        {
            controller.FreezeMovementOnDeath();
        }

        HUDManager hud = Object.FindFirstObjectByType<HUDManager>();
        if (hud != null)
        {
            hud.StopTimer();

            float survivalTime = Time.timeSinceLevelLoad;
            HighScoreManager.RecordMatchPerformance(survivalTime);
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}








