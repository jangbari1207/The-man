using System.Collections;

using UnityEngine;

public class Boss2HitDead : MonoBehaviour
{
    private Boss2Move bossMove;
    [Header("Knockback Settings")]
    [SerializeField] private float knockbackForce = 6.0f;
    [SerializeField] private float knockbackDuration = 0.2f;
    private Animator ani;
    private SpriteRenderer sr;
    private Collider2D myCollider;
    private Rigidbody2D rb;
    private Health myHealth;
    public static Boss2HitDead Instance;
    public bool isDead = false;
    private bool isKnockback = false;
    private float originalAttackPointX;
    private float lastAttackTime;
    [SerializeField] private Transform player;
    private Boss2Skill boss2Skill;
    private Boss2Attack boss2Attack;
    private void Awake()
    {
        boss2Skill = GetComponent<Boss2Skill>();
        boss2Attack = GetComponent<Boss2Attack>();
        Instance = this;
        bossMove = GetComponent<Boss2Move>();
        ani = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        myCollider = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();

        myHealth = GetComponent<Health>();
        if (myHealth != null)
        {
            myHealth.OnDamage += CheckIfDead;
        }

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
            if (bossMove != null && bossMove.IsAttacking)
            {
                return;
            }

            ani.SetTrigger("Hit");
            ApplyKnockback();
        }
    }
    private void ApplyKnockback()
    {
        if (bossMove.IsAttacking) return;

       
        if (rb == null) return;
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.Boss2Hit);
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

        isKnockback = true;
        rb.linearVelocity = new Vector2(knockbackDirection * knockbackForce, rb.linearVelocity.y);

        StartCoroutine(KnockbackRoutine());
    }

    private IEnumerator KnockbackRoutine()
    {
        yield return new WaitForSeconds(knockbackDuration);

        isKnockback = false;

        if (!isDead && rb != null)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
    }
    private void Die()
    {
        isDead = true;
        if (bossMove != null)
        {
            bossMove.StopAllCoroutines();
            bossMove.enabled = false;
        }

        if (boss2Attack != null)
        {
            boss2Attack.StopAllCoroutines();
            boss2Attack.enabled = false;
        }

        if (boss2Skill != null)
        {
            boss2Skill.StopAllCoroutines();
            boss2Skill.enabled = false;
        }
        if (StageManager.Instance != null)
        {
            StageManager.Instance.EnemyDead();
        }
        if (myCollider != null) myCollider.enabled = false;
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.Boss2Die);
        }
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        ani.SetTrigger("Dead");
        Debug.Log($"<color=yellow>{gameObject.name}가 사망하여 파괴됩니다.</color>");
        Destroy(gameObject, 3f);
    }
    
    private void OnDestroy()
    {
        if (myHealth != null)
        {
            myHealth.OnDamage -= CheckIfDead;
        }
    }

}
