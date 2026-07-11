using System.Collections;
using UnityEngine;

public class Boss1HitDead : MonoBehaviour
{
    private Boss1Move bossMove;
    [Header("Knockback Settings")]
    [SerializeField] private float knockbackForce = 6.0f;
    [SerializeField] private float knockbackDuration = 0.2f;
    private Animator ani;
    private SpriteRenderer sr;
    private Collider2D myCollider;
    private Rigidbody2D rb;
    private Health myHealth;
    public static Boss1HitDead Instance;
    public bool isDead = false;
    private bool isKnockback = false; 
    private float originalAttackPointX;
    private float lastAttackTime;
    [SerializeField] private Transform player;
    private Boss1Attack boss1Attack;
    private BossSkill boss1Skill;

    private void Awake()
    {
        boss1Attack = GetComponent<Boss1Attack>();
        boss1Skill = GetComponent<BossSkill>();
        Instance = this;
        bossMove = GetComponent<Boss1Move>();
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
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.Boss1Hit);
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

        if (boss1Attack != null)
        {
            boss1Attack.StopAllCoroutines();
            boss1Attack.enabled = false;
        }

        if (boss1Skill != null)
        {
            boss1Skill.StopAllCoroutines();
            boss1Skill.enabled = false;
        }
        if (StageManager.Instance != null)
        {
            StageManager.Instance.EnemyDead();
        }
        if (myCollider != null) myCollider.enabled = false;
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.Boss1Die);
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

}
