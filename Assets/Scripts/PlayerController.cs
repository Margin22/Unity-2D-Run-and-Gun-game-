using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float maxHorizontalSpeed;
    public float JumpForce;

    private float _horizontal;
    private bool _grounded;

    public Transform groundCheck;
    public float groundCheckRadius;
    public LayerMask whatIsGround;

    public bool IsFalling;
    public Animator animator;

    [Header("Audio")]
    public AudioClip jumpClip;   

    private AudioSource _audioSource;

    private void Start()
    {
        animator = GetComponent<Animator>();
        _audioSource = GetComponent<AudioSource>();  
    }

    private void FixedUpdate()
    {
        _grounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, whatIsGround);
        animator.SetBool("IsGrounded", _grounded);

        IsFalling = GetComponent<Rigidbody2D>().linearVelocity.y < -0.1f;
        animator.SetBool("IsFalling", IsFalling);
    }

    private void Update()
    {
        HandleMovement();
        HandleJump();
    }

    private void HandleMovement()
    {
        if (Input.GetKey(KeyCode.D))
        {
            _horizontal = maxHorizontalSpeed;
            FaceDirection(1);
        }
        else if (Input.GetKey(KeyCode.A))
        {
            _horizontal = -maxHorizontalSpeed;
            FaceDirection(-1);
        }
        else
        {
            _horizontal = 0f;
        }

        Vector2 vel = GetComponent<Rigidbody2D>().linearVelocity;
        GetComponent<Rigidbody2D>().linearVelocity = new Vector2(_horizontal, vel.y);

        animator.SetFloat("MoveSpeed", Mathf.Abs(_horizontal));
    }

    private void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && _grounded)
        {
            GetComponent<Rigidbody2D>().AddForce(Vector2.up * JumpForce, ForceMode2D.Force);
            PlayJumpSFX();   
        }
    }

    private void FaceDirection(int dir)
    {
        transform.localScale = new Vector3(dir, 1, 1);
    }

    private void PlayJumpSFX()
    {
        if (_audioSource != null && jumpClip != null)
        {
            _audioSource.PlayOneShot(jumpClip);
        }
    }
}
