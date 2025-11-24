using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthManager : MonoBehaviour
{
    public int MaxHealth;
    public int currentHealth;

    public PlayerController playerReference;
    public Slider HealthSlider;

    [Header("Audio")]
    [Tooltip("Sound that plays when the player dies.")]
    public AudioClip deathClip;

    private void Start()
    {
        HealthSlider = GameObject.FindGameObjectWithTag("PlayerHealthBar").GetComponent<Slider>();
        HealthSlider.maxValue = MaxHealth;
        HealthSlider.minValue = 0;

        currentHealth = MaxHealth;
    }

    private void Update()
    {
        HealthSlider.value = currentHealth;
    }

    public void increaseHealth(int hp)
    {
        currentHealth = Mathf.Min(currentHealth + hp, MaxHealth);
    }

    public void decreaseHealth(int damage)
    {
        currentHealth -= damage;
        if (IsDead())
        {
            ExecuteDeath();
        }
    }

    private bool IsDead() => currentHealth <= 0;

    private void ExecuteDeath()
    {
        PlayDeathSFX();  

        Time.timeScale = 0f;
        Destroy(playerReference);
        Destroy(gameObject);
    }

    private void PlayDeathSFX()
    {
        if (deathClip != null)
        {
            AudioSource.PlayClipAtPoint(deathClip, transform.position);
        }
    }
}
