using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthManager : MonoBehaviour
{
    [Header("Health Settings")]
    public int MaxHealth = 100;
    public int currentHealth;

    [Tooltip("UI slider that displays the boss health.")]
    public Slider HealthSlider;

    [Header("Desperation Settings")]
    [Range(0f, 1f)]
    public float DesperationPercent = 0.5f;

    [Tooltip("Has the desperation state already been triggered?")]
    public bool HasDesperationTriggered;

    [Tooltip("Enemy behaviour script that will respond to desperation calls.")]
    public EnemyController enemyReference;

    [Header("Audio")]
    [Tooltip("Sound that plays when this enemy dies.")]
    public AudioClip deathClip;

    private AudioSource _audioSource;

    private void Start()
    {
        InitializeHealth();

        _audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        UpdateHealthBar();
    }

    private void InitializeHealth()
    {
        currentHealth = MaxHealth;
        HasDesperationTriggered = false;

        if (HealthSlider == null)
        {
            GameObject sliderObj = GameObject.FindGameObjectWithTag("BossHealthBar");
            if (sliderObj != null)
            {
                HealthSlider = sliderObj.GetComponent<Slider>();
            }
        }

        if (HealthSlider != null)
        {
            HealthSlider.minValue = 0f;
            HealthSlider.maxValue = MaxHealth;
            HealthSlider.value = MaxHealth;
        }
    }

    private void UpdateHealthBar()
    {
        if (HealthSlider != null)
        {
            HealthSlider.value = currentHealth;
        }
    }

    public void DecreaseHealth(int damage)
    {
        currentHealth -= damage;
        TriggerDesperationIfNeeded();

        if (IsDead())
        {
            HandleDeath();
        }
    }

    public bool IsDead()
    {
        return currentHealth <= 0;
    }

    private void HandleDeath()
    {
        if (_audioSource != null && deathClip != null)
        {
            _audioSource.PlayOneShot(deathClip);
        }

        var anim = GetComponent<Animator>();
        if (anim != null)
        {
            anim.SetBool("IsDead", true);
        }

        if (enemyReference != null)
        {
            enemyReference.DisableSelf();
        }
    }

    private void TriggerDesperationIfNeeded()
    {
        if (HasDesperationTriggered || enemyReference == null)
        {
            return;
        }

        float threshold = MaxHealth * DesperationPercent;
        bool belowThreshold = currentHealth <= threshold;

        if (belowThreshold)
        {
            enemyReference.SendMessage("DesperationMode", SendMessageOptions.DontRequireReceiver);
            HasDesperationTriggered = true;
        }
    }
}
