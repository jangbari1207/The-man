using System.Collections;
using UnityEngine;

public class Boss3Move : MonoBehaviour
{
    public LayerMask PlayerLayer;
    public float FindRange = 8f;
    public float MoveSpeed = 3f;

    private Animator ani;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    [SerializeField] private Transform player;
    private bool isDead = false;

    public bool IsAttacking => isAttacking;
    [Header("Attack Settings")]
    [SerializeField] private float attackCooldown = 1f;
    private float lastAttackTime = -1f;
    public bool isAttacking = false;

    public float attackStartRange = 1.5f;

    private int attackCount = 0;
    [SerializeField] private float jumpForce = 400f;
    private bool isJump = false;
    [SerializeField] private float jumpCool = 4f;
    private float lastJump = -4f;
    private bool wasPlayerDetected = false;

    // [추가] 보스의 공중 상태를 체크하기 위한 변수
    private bool isGrounded = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        ani = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    public void SetAttacking(bool state)
    {
        isAttacking = state;
        if (state)
        {
            StopMoving();
            ani.SetFloat("Speed", 0);
        }
    }

    void Update()
    {
        if (isDead) return;
        if (isAttacking) return;

        if (Boss3Skill.instance != null && Boss3Skill.instance.isDefending)
        {
            ani.SetFloat("Speed", 0);
            StopMoving();
            return;
        }
        Collider2D playerCollider = Physics2D.OverlapCircle(transform.position, FindRange, PlayerLayer);

        if (playerCollider != null && !Boss3Skill.instance.isSkill)
        {
            if (!wasPlayerDetected)
            {
                wasPlayerDetected = true;
                lastJump = Time.time;
            }
            OnJump();
            HandleMovement(playerCollider.transform.position);
        }
        else
        {
            if (playerCollider == null)
            {
                wasPlayerDetected = false;
            }
            ani.SetFloat("Speed", 0);
            StopMoving();
        }
    }

    private void OnJump()
    {
        if (Time.time >= lastJump + jumpCool)
        {
            isJump = true;
            isGrounded = false; // [추가] 점프하는 순간 즉시 공중 상태로 변경

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySfx(SoundManager.SfxType.NinjaJump);
            }
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            ani.SetTrigger("Jump");
            lastJump = Time.time;
        }
    }

    // [수정] 땅에 붙어있을 때만 발소리가 나도록 조건 추가
    public void PlayFootstep()
    {
        if (isGrounded && SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.NinjaMove);
        }
    }

    void HandleMovement(Vector3 targetPosition)
    {
        float distanceX = Mathf.Abs(targetPosition.x - transform.position.x);
        float directionToPlayer = targetPosition.x < transform.position.x ? -1f : 1f;

        if (directionToPlayer < 0)
        {
            transform.localScale = new Vector3(1f, 1f, 1f);
        }
        else if (directionToPlayer > 0)
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);
        }

        if (distanceX > attackStartRange)
        {
            ani.SetFloat("Speed", 1);
            rb.linearVelocity = new Vector2(directionToPlayer * MoveSpeed, rb.linearVelocity.y);
        }
        else
        {
            ani.SetFloat("Speed", 0);
            StopMoving();

            if (distanceX <= attackStartRange && Time.time >= lastAttackTime + attackCooldown && !Boss3Skill.instance.isSkill)
            {
                StartCoroutine(AttackRoutine());
            }
        }
    }

    void StopMoving()
    {
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        lastAttackTime = Time.time;

        if (attackCount == 0)
        {
            ani.SetTrigger("Attack1");
            attackCount++;
        }
        else if (attackCount == 1)
        {
            ani.SetTrigger("Attack2");
            attackCount++;
        }
        else
        {
            ani.SetTrigger("Attack3");
            attackCount = 0;
        }

        yield return new WaitForSeconds(0.6f);

        isAttacking = false;
    }

    // ==========================================
    // [추가] 플레이어와 동일한 충돌 기반 땅 감지 로직
    // ==========================================
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;
        CheckGrounded(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (isDead) return;
        CheckGrounded(collision);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
    }

    private void CheckGrounded(Collision2D collision)
    {
        foreach (ContactPoint2D contact in collision.contacts)
        {
            // 위를 바라보는 법선 벡터(발밑에 땅이 있음) 체크
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                isJump = false; // 점프 상태 해제
                return;
            }
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, FindRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position + Vector3.left * attackStartRange, transform.position + Vector3.right * attackStartRange);
    }
}