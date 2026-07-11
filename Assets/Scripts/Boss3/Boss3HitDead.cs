using System.Collections;
using UnityEngine;

public class Boss3HitDead : MonoBehaviour
{
    private Boss3Move bossMove;
    [Header("Knockback Settings")]
    [SerializeField] private float knockbackForce = 6.0f;
    [SerializeField] private float knockbackDuration = 0.2f;
    private Animator ani;
    private SpriteRenderer sr;
    private Collider2D myCollider;
    private Rigidbody2D rb;
    private Health myHealth;

    public bool isDead = false;
    private bool isKnockback = false;
    private float originalAttackPointX;
    private float lastAttackTime;
    [SerializeField] private Transform player;

    public static Boss3HitDead instance;

    [SerializeField] private GameObject DeadEffect;
    [SerializeField] private GameObject FinalBoss;
    
    private void Awake()
    {
        instance = this;
        bossMove = GetComponent<Boss3Move>();
        ani = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        myCollider = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();

        myHealth = GetComponent<Health>();
        if (myHealth != null)
        {
            myHealth.OnDamage += CheckIfDead; //데미지가 발생할때 CheckIfDead를 실행해라
        }

    }
    private void CheckIfDead(DamageResultData data)
    {
        if (isDead) return;
        if (Boss3Skill.instance != null && Boss3Skill.instance.isDefending)
        {
            
            return; 
        }
        
        if (myHealth.IsDestroyed)
        {
            FinalBoss.SetActive(true);
            Die();
        }
        else
        {
            if (bossMove != null && bossMove.IsAttacking || Boss3Skill.instance.isSkill)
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
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.NinjaHit);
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

        if (myCollider != null) myCollider.enabled = false;
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.NinjaDie);
        }
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
        Instantiate(DeadEffect,transform.position,Quaternion.identity);
        Debug.Log($"<color=yellow>{gameObject.name}가 사망하여 파괴됩니다.</color>");
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (myHealth != null)
        {
            myHealth.OnDamage -= CheckIfDead;
        }
    }

}
