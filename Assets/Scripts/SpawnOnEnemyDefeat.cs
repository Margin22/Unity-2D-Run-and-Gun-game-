using UnityEngine;

public class SpawnOnEnemyDefeat : MonoBehaviour
{
    [Header("References")]
    public EnemyHealthManager BossHealthReference;

    [Header("Audio")]
    [Tooltip("Sound that plays when the boss is defeated.")]
    public AudioClip winClip;

    private AudioSource _audioSource;
    private bool _hasPlayedWinSFX;

    private void Start()
    {
        if (BossHealthReference == null)
        {
            BossHealthReference = FindObjectOfType<EnemyHealthManager>();
        }

        _audioSource = GetComponent<AudioSource>(); 
        ToggleAppearance(false);
        _hasPlayedWinSFX = false;
    }

    private void Update()
    {
        if (BossHealthReference == null)
        {
            return;
        }

        if (BossHealthReference.IsDead())
        {
            ToggleAppearance(true);

            if (!_hasPlayedWinSFX)
            {
                PlayWinSFX();
                _hasPlayedWinSFX = true;
            }
        }
    }

    private void ToggleAppearance(bool active)
    {
        var sprite = GetComponent<SpriteRenderer>();
        if (sprite != null)
        {
            sprite.enabled = active;
        }

        var doorController = GetComponent<DoorEnterController>();
        if (doorController != null)
        {
            doorController.enabled = active;
        }
    }

    private void PlayWinSFX()
    {
        if (winClip == null)
        {
            return;
        }

        if (_audioSource != null)
        {
            _audioSource.PlayOneShot(winClip);
        }
        else
        {
            AudioSource.PlayClipAtPoint(winClip, transform.position);
        }
    }
}
