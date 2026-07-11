using UnityEngine;
using System.Collections;

public class Skeleton : MonoBehaviour
{
    private Animator ani;
    private SpriteRenderer sr;
    private Collider2D myCollider;
    private Rigidbody2D rb;
    private Health myHealth;

    [Header("Attack Settings")]
    public Transform attackPoint;
    public float attackRange = 0.5f;
    public LayerMask playerLayer;
    [SerializeField] private Transform player;
    public float detectRange = 5.0f;
    public float attackStartRange = 1.5f;
    [SerializeField] private float attackCooldown = 1.5f;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 2.0f;

    [Header("Knockback Settings")]
    [SerializeField] private float knockbackForce = 5.0f;
    [SerializeField] private float knockbackDuration = 0.2f;

    private bool isDead = false;
    private bool isAttacking = false;
    private bool isReacting = false;
    private bool isKnockback = false;
    private float originalAttackPointX;
    private float lastAttackTime;

    private void Awake()
    {
        ani = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        myCollider = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();

        myHealth = GetComponent<Health>();
        if (myHealth != null)
        {
            myHealth.OnDamage += CheckIfDead;
        }

        if (attackPoint != null)
        {
            originalAttackPointX = attackPoint.localPosition.x;
        }
    }

    void Update()
    {
        if (isDead) return;

        if (isKnockback) return;

        if (isAttacking || isReacting) return;

        Collider2D playerInSight = Physics2D.OverlapCircle(transform.position, detectRange, playerLayer);

        if (playerInSight != null)
        {
            if (player == null)
            {
                player = playerInSight.transform;
                StartCoroutine(ReactRoutine());
                return;
            }

            float distanceToPlayer = Vector2.Distance(transform.position, player.position);

            FlipTowardsPlayer();

            if (distanceToPlayer <= attackStartRange)
            {
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
                ani.SetFloat("Speed", 0f);

                if (Time.time >= lastAttackTime + attackCooldown)
                {
                    isAttacking = true;
                   
                    ani.SetTrigger("Attack");
                    lastAttackTime = Time.time;
                }
            }
            else
            {
                MoveTowardsPlayer();
            }
        }
        else
        {
            player = null;

            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            ani.SetFloat("Speed", 0f);
        }
    }

    private IEnumerator ReactRoutine()
    {
        isReacting = true;

        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        ani.SetFloat("Speed", 0f);

        FlipTowardsPlayer();
        ani.SetTrigger("React");

        yield return new WaitForSeconds(1.0f);

        isReacting = false;
    }

    private void FlipTowardsPlayer()
    {
        if (player == null || sr == null || isAttacking) return;

        if (player.position.x < transform.position.x)
        {
            sr.flipX = true;
            if (attackPoint != null)
            {
                attackPoint.localPosition = new Vector3(originalAttackPointX, attackPoint.localPosition.y, attackPoint.localPosition.z);
            }
        }
        else if (player.position.x > transform.position.x)
        {
            sr.flipX = false;
            if (attackPoint != null)
            {
                attackPoint.localPosition = new Vector3(-originalAttackPointX, attackPoint.localPosition.y, attackPoint.localPosition.z);
            }
        }
    }

    private void MoveTowardsPlayer()
    {
        if (player == null || rb == null) return;

        float direction = player.position.x < transform.position.x ? -1f : 1f;
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
        ani.SetFloat("Speed", moveSpeed);
    }

    public void CheckAttack()
    {
        if (isDead) return;

        Collider2D hitPlayer = Physics2D.OverlapCircle(attackPoint.position, attackRange, playerLayer);

        if (hitPlayer != null)
        {
          
            DamageData damageData = DamageData.Create(myHealth, 5);

            DamageableResources playerTarget = hitPlayer.GetComponent<DamageableResources>();
            if (playerTarget != null)
            {
                playerTarget.GetDamage(damageData);
               
                if (CameraShake.Instance != null)
                {
                    CameraShake.Instance.Flash();
                }
            }
        }
    }

    public void EndAttack()
    {
        isAttacking = false;
    }

    private void CheckIfDead(DamageResultData data)
    {
        if (isDead) return;

        if (myHealth.IsDestroyed)
        {
            Die();
        }
        else
        {
            if (isAttacking || isReacting)
            {
               
                return;
            }

            ani.SetTrigger("Hit");
            ApplyKnockback();
        }
    }
    public void PlayAttackSound()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.BoneAttack);
        }
    }
    private void ApplyKnockback()
    {
        if (rb == null) return;

        // 🎵 [수정] 스켈레톤이 무기에 맞는 "그 즉시" 피격 사운드가 울리도록 맨 위로 올립니다!
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.BoneHit);
        }

        float knockbackDirection = 0f;

        if (player != null)
        {
            knockbackDirection = transform.position.x < player.position.x ? -1f : 1f;
        }
        else
        {
            knockbackDirection = sr.flipX ? 1f : -1f;
        }

        StopAllCoroutines();
        isReacting = false;
        isAttacking = false;

        isKnockback = true;
        rb.linearVelocity = new Vector2(knockbackDirection * knockbackForce, rb.linearVelocity.y);

        StartCoroutine(KnockbackRoutine());
    }

    private IEnumerator KnockbackRoutine()
    {
        yield return new WaitForSeconds(knockbackDuration);

        isKnockback = false;

        // ❌ 기존에 여기에 있던 PlaySfx 코드는 위(ApplyKnockback)로 올라갔으므로 삭제합니다.

        if (!isDead && rb != null)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
    }

    private void Die()
    {
        isDead = true;
        if (StageManager.Instance != null)
        {
            StageManager.Instance.EnemyDead();
        }
        if (myCollider != null) myCollider.enabled = false;

        // 🎵 사망할 때 뼈가 바스라지는 소리가 나도록 유지 (피격음과 다르게 하고 싶다면 BoneDie 등으로 세팅)
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.BoneHit);
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        ani.SetTrigger("Dead");
        Debug.Log($"<color=yellow>{gameObject.name}가 사망하여 파괴됩니다.</color>");
        Destroy(gameObject, 1.0f);
    }

    private void OnDestroy()
    {
        if (myHealth != null)
        {
            myHealth.OnDamage -= CheckIfDead;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRange);
        }

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange);

        Gizmos.color = new Color(1.0f, 0.6f, 0.0f);
        Gizmos.DrawWireSphere(transform.position, attackStartRange);
    }
}