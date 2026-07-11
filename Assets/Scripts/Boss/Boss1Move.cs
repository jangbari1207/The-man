using System.Collections;
using UnityEngine;

public class Boss1Move : MonoBehaviour
{
    public LayerMask PlayerLayer;
    public float FindRange = 8f;
    public float MoveSpeed = 3f;
    public float StopDistance = 2.5f;

    private Animator ani;
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private Vector3 startPosition;

    [Header("Dash Settings")]
    [SerializeField] private int dashForce = 12;
    [SerializeField] private float dashTime = 0.2f;
    [SerializeField] private float dashCooldown = 4.0f;

    private float lastDashTime = 0f;
    private bool isDashing = false;

    [Header("Attack Settings")]
    [SerializeField] private float attackCooldown = 2.5f;
    private float lastAttackTime = -2.5f;

    public bool isAttacking = false;
    public bool IsAttacking => isAttacking;

    [Header("Jump Settings")]
    [SerializeField] private float jumpForce = 400f;
    [SerializeField] private float jumpCool = 4f;

    private float lastJump = 0f;
    private bool isJump = false;

    private BossSkill bossskill;

    private bool wasPlayerDetected = false;
    private bool canDetectPlayer = false;

    private void Awake()
    {
        startPosition = transform.position;

        rb = GetComponent<Rigidbody2D>();
        ani = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

        bossskill = GetComponent<BossSkill>();
    }

    private void Update()
    {
        if (!canDetectPlayer)
            return;

        if (isDashing || isAttacking)
            return;

        if (bossskill != null && bossskill.isSkill)
            return;

        Collider2D playerCollider = Physics2D.OverlapCircle(transform.position, FindRange, PlayerLayer);

        if (playerCollider != null)
        {
            if (!wasPlayerDetected)
            {
                wasPlayerDetected = true;

                lastDashTime = Time.time;
                lastJump = Time.time;

                if (bossskill != null)
                {
                    bossskill.StartSkill();
                }
            }

            if (Time.time >= lastDashTime + dashCooldown)
            {
                StartCoroutine(DashRoutine());
                return;
            }

            OnJump();
            HandleMovement(playerCollider.transform.position);
        }
        else
        {
            wasPlayerDetected = false;

            ani.SetFloat("Move", 0);
            StopMoving();
        }
    }

    private void OnJump()
    {
        if (Time.time >= lastJump + jumpCool)
        {
            isJump = true;

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

            ani.SetTrigger("Jump");

            lastJump = Time.time;
        }
    }

    private void HandleMovement(Vector3 targetPosition)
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

        if (distanceX > StopDistance)
        {
            ani.SetFloat("Move", 1);
            rb.linearVelocity = new Vector2(directionToPlayer * MoveSpeed, rb.linearVelocity.y);
        }
        else
        {
            ani.SetFloat("Move", 0);
            StopMoving();

            if (Time.time >= lastAttackTime + attackCooldown)
            {
                StartCoroutine(AttackRoutine());
            }
        }
    }

    private void StopMoving()
    {
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
    }

    private IEnumerator DashRoutine()
    {
        isDashing = true;
        lastDashTime = Time.time;

        ani.SetFloat("Move", 0);
        ani.SetTrigger("Dash");

        float dir = transform.localScale.x > 0 ? -1f : 1f;
        rb.linearVelocity = new Vector2(dir * dashForce, 0f);

        yield return new WaitForSeconds(dashTime);

        StopMoving();
        isDashing = false;
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        lastAttackTime = Time.time;

        ani.SetTrigger("Attack");

        yield return new WaitForSeconds(1.333f);

        isAttacking = false;
    }

    public void ResetBoss()
    {
        StopAllCoroutines();

        canDetectPlayer = false;

        isDashing = false;
        isAttacking = false;
        isJump = false;
        wasPlayerDetected = false;

        lastDashTime = 0f;
        lastJump = 0f;
        lastAttackTime = -attackCooldown;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        transform.position = startPosition;

        if (ani != null)
        {
            ani.ResetTrigger("Attack");
            ani.ResetTrigger("Dash");
            ani.ResetTrigger("Jump");
            ani.SetFloat("Move", 0);
        }

        if (bossskill != null)
        {
            bossskill.ResetSkill();
        }
    }

    public void EnableDetect()
    {
        canDetectPlayer = true;
        wasPlayerDetected = false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, FindRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(
            transform.position + Vector3.left * StopDistance,
            transform.position + Vector3.right * StopDistance
        );
    }
}