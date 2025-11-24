using UnityEngine;

public class DamagePlayer : MonoBehaviour
{
    [Header("Attack Settings")]
    public int AttackPower = 1;

    [Header("Audio")]
    public AudioClip damageClip;   
    private AudioSource _audioSource;

    private void Awake()
    {
       
        _audioSource = GetComponent<AudioSource>();

        if (_audioSource == null && damageClip != null)
        {
            _audioSource = gameObject.AddComponent<AudioSource>();
            _audioSource.playOnAwake = false;
            _audioSource.spatialBlend = 0f; 
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        TryApplyDamage(other);
    }

    private void TryApplyDamage(Collider2D playerCollider)
    {
        var health = playerCollider.GetComponent<PlayerHealthManager>();
        if (health == null)
        {
            return;
        }

        health.decreaseHealth(AttackPower);  
        PlayDamageSFX();                     
    }

    private void PlayDamageSFX()
    {
        if (_audioSource != null && damageClip != null)
        {
            _audioSource.PlayOneShot(damageClip);
        }
    }
}
