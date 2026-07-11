using System.Collections;
using UnityEngine;

public class Boss2Move : MonoBehaviour
{
    public LayerMask PlayerLayer;
    public float FindRange = 8f;
    public float MoveSpeed = 3f;
    public float StopDistance = 2.5f;

    private Animator ani;
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private Vector3 startPosition;
    private Boss2Skill boss2Skill;

    public bool IsAttacking => isAttacking;

    [Header("Attack Settings")]
    [SerializeField] private float attackCooldown = 2.5f;
    private float lastAttackTime = -2.5f;
    public bool isAttacking = false;

    private bool canDetectPlayer = false;
    private bool wasPlayerDetected = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        ani = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

        startPosition = transform.position;
        boss2Skill = GetComponent<Boss2Skill>();
    }

    private void Update()
    {
        if (!canDetectPlayer)
            return;

        if (isAttacking)
            return;

        if (boss2Skill != null && boss2Skill.isSkill)
            return;

        Collider2D playerCollider = Physics2D.OverlapCircle(transform.position, FindRange, PlayerLayer);

        if (playerCollider != null)
        {
            if (!wasPlayerDetected)
            {
                wasPlayerDetected = true;

                if (boss2Skill != null)
                {
                    boss2Skill.StartSkill();
                }
            }

            HandleMovement(playerCollider.transform.position);
        }
        else
        {
            wasPlayerDetected = false;

            ani.SetFloat("Move", 0);
            StopMoving();
        }
    }

    private void HandleMovement(Vector3 targetPosition)
    {
        float distanceX = Mathf.Abs(targetPosition.x - transform.position.x);
        float directionToPlayer = targetPosition.x < transform.position.x ? -1f : 1f;

        if (directionToPlayer < 0)
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);
        }
        else if (directionToPlayer > 0)
        {
            transform.localScale = new Vector3(1f, 1f, 1f);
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

    public void PlayFootstep()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.Boss2Walk);
        }
    }

    private void StopMoving()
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

        ani.SetTrigger("Attack");

        yield return new WaitForSeconds(1.083f);

        isAttacking = false;
    }

    public void SetAttacking(bool state)
    {
        isAttacking = state;

        if (state)
        {
            StopMoving();
            ani.SetFloat("Move", 0);
        }
    }

    public void ResetBoss()
    {
        StopAllCoroutines();

        canDetectPlayer = false;
        wasPlayerDetected = false;

        isAttacking = false;
        lastAttackTime = -attackCooldown;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        transform.position = startPosition;
        transform.localScale = Vector3.one;

        if (ani != null)
        {
            ani.ResetTrigger("Attack");
            ani.SetFloat("Move", 0);
        }

        if (boss2Skill != null)
        {
            boss2Skill.ResetSkill();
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