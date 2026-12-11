using UnityEngine;

[RequireComponent(typeof(Animator), typeof(Rigidbody))]
public class CharacterAnimator : MonoBehaviour
{
    // ─── Referências ───────────────────────────────────────────
    [Header("Referências")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Movimento")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float runSpeed = 6f;
    [SerializeField] private float jumpForce = 8f;

    [Header("Idle Variation")]
    [SerializeField] private float idleVariationDelay = 4f;

    // ─── Animator ──────────────────────────────────────────────
    private Animator _animator;
    private bool _isGrounded;
    private bool _isDead;
    private float _idleTimer;

    private static readonly int SpeedHash         = Animator.StringToHash("Speed");
    private static readonly int IsRunningHash     = Animator.StringToHash("IsRunning");
    private static readonly int IsGroundedHash    = Animator.StringToHash("IsGrounded");
    private static readonly int IdleVariationHash = Animator.StringToHash("IdleVariation");
    private static readonly int JumpHash          = Animator.StringToHash("Jump");
    private static readonly int AttackHash        = Animator.StringToHash("Attack");
    private static readonly int HitHash           = Animator.StringToHash("Hit");
    private static readonly int DeathHash         = Animator.StringToHash("Death");

    private void Awake()
{
    _animator = GetComponent<Animator>();
    rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
}   

    private void Update()
    {
        if (_isDead) return;

        HandleMovement();
        HandleJump();
        HandleAttack();
        UpdateIdleTimer();
    }

    // ─── Movimento (setas) ─────────────────────────────────────
   private void HandleMovement()
{
    float h = ((Input.GetKey(KeyCode.RightArrow)) ? 1f : 0f)
            - ((Input.GetKey(KeyCode.LeftArrow))  ? 1f : 0f);
    float v = ((Input.GetKey(KeyCode.UpArrow))    ? 1f : 0f)
            - ((Input.GetKey(KeyCode.DownArrow))  ? 1f : 0f);

    Vector3 move = new Vector3(h, 0f, v);

    bool running = Input.GetKey(KeyCode.LeftControl) && move.magnitude > 0.1f;
    float currentSpeed = running ? runSpeed : walkSpeed;

    if (move.magnitude > 0.1f)
    {
        move.Normalize();
        rb.linearVelocity = new Vector3(move.x * currentSpeed, rb.linearVelocity.y, move.z * currentSpeed);
    }
    else
    {
        rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
    }

    float speedNorm = move.magnitude > 0.1f ? 1f : 0f;

    _animator.SetFloat(SpeedHash, speedNorm, 0.1f, Time.deltaTime);
    _animator.SetBool(IsRunningHash, running);

    if (speedNorm > 0f)
    {
        _idleTimer = 0f;
        _animator.SetBool(IdleVariationHash, false);
    }
}   

    // ─── Pulo (seta para cima) ─────────────────────────────────
    private void HandleJump()
    {
        _isGrounded = Physics.CheckSphere(groundCheck.position, groundRadius, groundLayer);
        _animator.SetBool(IsGroundedHash, _isGrounded);

        if (Input.GetKeyDown(KeyCode.UpArrow) && _isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
            _animator.SetTrigger(JumpHash);
        }
    }

    // ─── Ataque (Espaço) ───────────────────────────────────────
    private void HandleAttack()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            _animator.ResetTrigger(AttackHash);
            _animator.SetTrigger(AttackHash);
        }
    }

    // ─── Idle Variation Timer ──────────────────────────────────
    private void UpdateIdleTimer()
    {
        float speed = _animator.GetFloat(SpeedHash);
        if (speed < 0.1f && _isGrounded)
        {
            _idleTimer += Time.deltaTime;
            if (_idleTimer >= idleVariationDelay)
            {
                _animator.SetBool(IdleVariationHash, true);
            }
        }
        else
        {
            _idleTimer = 0f;
        }
    }

    // ─── API pública ───────────────────────────────────────────

    public void TakeHit()
    {
        if (_isDead) return;
        _animator.ResetTrigger(HitHash);
        _animator.SetTrigger(HitHash);
    }

    public void Die()
    {
        if (_isDead) return;
        _isDead = true;
        _animator.ResetTrigger(DeathHash);
        _animator.SetTrigger(DeathHash);
        rb.constraints = RigidbodyConstraints.FreezeAll;
    }

    public bool IsDeathAnimationComplete()
    {
        if (!_isDead) return false;
        AnimatorStateInfo info = _animator.GetCurrentAnimatorStateInfo(0);
        return info.IsName("Death") && info.normalizedTime >= 1.0f;
    }
}   