using UnityEngine;

public class blob : EnemyController
{
    [Header("Cycle Settings")]
    public float CycleCooldownTime;
    private float _cycleTimer;

    [Header("Rise Settings")]
    public float RiseTime;
    private float _riseTimer;
    private bool _isRising;

    [Header("Attack Settings")]
    public float AttackTime;
    private float _attackTimer;
    private bool _isAttacking;

    [Header("Jump Settings")]
    public float DropHeight;

    [Header("References")]
    public GameObject shockWave;
    public float DesperationSpeedModifier;
    public Animator animator;
    public EnemyHealthManager enemyHealthManager;

    [Header("Audio")]
    public AudioClip jumpClip;   
    public AudioClip shootClip;  
    private AudioSource _audioSource;

    private PlayerController _player;
    private float _groundLevel;
    private Vector3 _startPos;
    private Vector3 _endPos;

    private void Start()
    {
        _player = FindObjectOfType<PlayerController>();
        _cycleTimer = CycleCooldownTime;
        _groundLevel = transform.position.y;
        animator = GetComponent<Animator>();
        enemyHealthManager = GetComponent<EnemyHealthManager>();

     
        _audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        animator.SetBool("IsRising", _isRising);
        animator.SetBool("IsAttacking", _isAttacking);

        if (!_isRising && !_isAttacking)
        {
            if (RunCooldown())
            {
                _isRising = true;
                PrepareRise();
                if (IsInDesperation()) DoShockwaveBurst();
            }
        }
        else if (_isRising)
        {
            if (ProcessRise())
            {
                _isRising = false;
                _isAttacking = true;
                PrepareAttack();
            }
        }
        else
        {
            if (ProcessAttack())
            {
                _isAttacking = false;
                DoShockwaveBurst();
            }
        }
    }

    private bool RunCooldown()
    {
        _cycleTimer -= Time.deltaTime;
        if (_cycleTimer <= 0f)
        {
            _cycleTimer = CycleCooldownTime;
            return true;
        }
        return false;
    }

    private void PrepareRise()
    {
        _startPos = transform.position;
        _endPos = _player.transform.position;
        _endPos.y = _groundLevel + DropHeight;

        PlayJumpSFX(); 
    }

    private bool ProcessRise()
    {
        _riseTimer += Time.deltaTime;
        if (_riseTimer >= RiseTime)
        {
            _riseTimer = 0f;
            return true;
        }
        LerpMovement(_riseTimer, RiseTime);
        return false;
    }

    private void PrepareAttack()
    {
        _startPos = transform.position;
        _endPos = new Vector3(_startPos.x, _groundLevel, _startPos.z);
    }

    private bool ProcessAttack()
    {
        _attackTimer += Time.deltaTime;
        if (_attackTimer >= AttackTime)
        {
            _attackTimer = 0f;
            return true;
        }
        LerpMovement(_attackTimer, AttackTime);
        return false;
    }

    private void LerpMovement(float t, float total)
    {
        float percent = t / total;
        transform.position = Vector3.Lerp(_startPos, _endPos, percent);
    }

    private void DoShockwaveBurst()
    {
        Vector3 spawnPos = new Vector3(transform.position.x, _groundLevel, transform.position.z);
        SpawnShockwave(spawnPos, true);
        SpawnShockwave(spawnPos, false);

        PlayShootSFX(); 
    }

    private void SpawnShockwave(Vector3 pos, bool left)
    {
        var obj = Instantiate(shockWave, pos, transform.rotation).GetComponent<EnemyWaves>();
        if (left)
            obj.StartGoLeft();
        else
            obj.StartGoRight();
    }

    public override void DesperationMode()
    {
        base.DesperationMode();

        CycleCooldownTime *= DesperationSpeedModifier;
        RiseTime *= DesperationSpeedModifier;
        AttackTime *= DesperationSpeedModifier;

        GetComponent<SpriteRenderer>().color = new Color(1f, 0.7f, 0.7f);
        animator.SetBool("IsInDesperation", true);
    }

    public override void DisableSelf()
    {
        enabled = false;
        enemyHealthManager.enabled = false;
    }

    public override void EnableSelf()
    {
        _cycleTimer = CycleCooldownTime;
        _riseTimer = 0f;
        _attackTimer = 0f;
        _isRising = false;
        _isAttacking = false;

        enabled = true;
        enemyHealthManager.enabled = true;
    }

    private void PlayJumpSFX()
    {
        if (_audioSource != null && jumpClip != null)
        {
            _audioSource.PlayOneShot(jumpClip);
        }
    }

    private void PlayShootSFX()
    {
        if (_audioSource != null && shootClip != null)
        {
            _audioSource.PlayOneShot(shootClip);
        }
    }
}
