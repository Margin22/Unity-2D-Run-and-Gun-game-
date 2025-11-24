using UnityEngine;

public class EnemyWaves : MonoBehaviour
{
    public float MaxSpeed;

    [Header("Audio (Optional)")]
    public AudioClip spawnClip;    
    public AudioClip destroyClip;   

    private AudioSource _audioSource;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();

        if (_audioSource == null && (spawnClip != null || destroyClip != null))
        {
            _audioSource = gameObject.AddComponent<AudioSource>();
            _audioSource.playOnAwake = false;
            _audioSource.spatialBlend = 0f; 
        }

        PlaySpawnSFX();
    }

    public void StartGoLeft()
    {
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.left * MaxSpeed;
    }

    public void StartGoRight()
    {
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.right * MaxSpeed;
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (!col.CompareTag("Player") && !col.CompareTag("Ground"))
        {
            PlayDestroySFX();
            Destroy(gameObject);
        }
    }

    private void PlaySpawnSFX()
    {
        if (_audioSource != null && spawnClip != null)
        {
            _audioSource.PlayOneShot(spawnClip);
        }
    }

    private void PlayDestroySFX()
    {
        if (_audioSource != null && destroyClip != null)
        {
            _audioSource.PlayOneShot(destroyClip);
        }
    }
}
