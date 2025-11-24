using UnityEngine;

public class BreakObject : MonoBehaviour
{
    [Header("Audio")]
    public AudioClip breakClip;   

    private AudioSource _audioSource;

    private void Awake()
    {
       
        _audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Breakable"))
        {
            return;
        }

        TriggerBreakOnTarget(other);
    }

    private void TriggerBreakOnTarget(Collider2D target)
    {
        PlayBreakSFX();                      
        target.gameObject.SendMessage("Break");
    }

    private void PlayBreakSFX()
    {
        if (_audioSource != null && breakClip != null)
        {
            _audioSource.PlayOneShot(breakClip);
        }
    }
}
