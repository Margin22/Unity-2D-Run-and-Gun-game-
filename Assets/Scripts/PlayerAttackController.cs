using UnityEngine;

public class PlayerAttackController : MonoBehaviour
{
    [Header("Attack Settings")]
    public GameObject StandardBullet;
    public Transform FirePoint;
    public float FireCooldownTime;

    private float _cooldown;
    public bool IsShooting;
    private Animator _anim;

    [Header("Audio")]
    public AudioClip shootClip;  

    private AudioSource _audioSource;

    private void Start()
    {
        _cooldown = 0f;
        _anim = GetComponent<Animator>();

        _audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        bool shootInput = Input.GetKey(KeyCode.RightShift);

        if (shootInput)
        {
            IsShooting = true;

            if (_cooldown <= 0f)
            {
                Instantiate(StandardBullet, FirePoint.position, FirePoint.rotation);
                PlayShootSFX();                    
                _cooldown = FireCooldownTime;
            }
        }
        else
        {
            IsShooting = false;
        }

        _cooldown -= Time.deltaTime;
        _anim.SetBool("IsShooting", IsShooting);
    }

    private void PlayShootSFX()
    {
        if (_audioSource != null && shootClip != null)
        {
            _audioSource.PlayOneShot(shootClip);
        }
    }
}
