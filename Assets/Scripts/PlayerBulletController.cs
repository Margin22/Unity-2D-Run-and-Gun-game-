using UnityEngine;

public class PlayerBulletController : MonoBehaviour
{
    public float MaxSpeed;
    public int AttackPower;

    [Header("Audio")]
    public AudioClip hitClip;
    [Range(0f, 3f)]
    public float hitVolume = 3f;  

    private PlayerController _player;

    private void Start()
    {
        _player = FindObjectOfType<PlayerController>();

        Vector2 direction = (_player.transform.localScale.x < 0) ? Vector2.left : Vector2.right;
        GetComponent<Rigidbody2D>().linearVelocity = direction * MaxSpeed;
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Enemy") && !col.isTrigger)
        {
            var enemyHealth = col.GetComponent<EnemyHealthManager>();
            if (enemyHealth != null)
            {
                enemyHealth.DecreaseHealth(AttackPower);
            }

            PlayHitSFX();   
            Destroy(gameObject);
        }
    }

    private void PlayHitSFX()
    {
        if (hitClip != null)
        {
            AudioSource.PlayClipAtPoint(hitClip, transform.position, hitVolume);
        }
    }
}
