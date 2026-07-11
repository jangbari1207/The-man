using System.Collections;

using UnityEngine;




public class Attack : MonoBehaviour
{
    private Animator ani;
    private bool canAttack = true;
    [Header("Attack Timing")]
    [SerializeField] private float attackCooldown = 0.4f;
    [SerializeField] private float attackDuration = 0.2f;
    private int attackCount = 0;
    public bool IsAttacking { get; private set; }
    private Player player;
    private Health myHealth;
    private SpriteRenderer sr;

    [Header("2D Overlap Damage Settings")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRange = 0.6f;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private int damageAmount = 10;
    private float originalAttackPointX;



    [Header("Skill")]
   
    bool isSkill;
    
    private void Awake()
    {
        ani = GetComponent<Animator>();
        player = GetComponent<Player>();
        myHealth = GetComponent<Health>();
        sr = GetComponent<SpriteRenderer>();

        if (attackPoint != null)
        {
            originalAttackPointX = attackPoint.localPosition.x;
        }
    }
    private void Update()
    {
        UpdateAttackPointPosition();

        if (Input.GetMouseButtonDown(0) && canAttack)
        {
            StartCoroutine(AttackRoutine());
        }
        
    }
    private void UpdateAttackPointPosition()
    {
        if (attackPoint == null || sr == null) return;

        if (sr.flipX)
        {
            attackPoint.localPosition = new Vector3(-originalAttackPointX, attackPoint.localPosition.y, attackPoint.localPosition.z);
        }
        else
        {
            attackPoint.localPosition = new Vector3(originalAttackPointX, attackPoint.localPosition.y, attackPoint.localPosition.z);
        }
    }
    private IEnumerator AttackRoutine()
    {
        canAttack = false;
        IsAttacking = true;

        attackCount++;
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.Slash);
        }
        if (attackCount < 3)
        {
            ani.SetTrigger("Attack1");
        }
        else if (attackCount == 3)
        {
            ani.SetTrigger("Attack2");
        }
        else
        {
            ani.SetTrigger("Attack3");
            attackCount = 0; 
        }

        CheckAndApplyDamage();

        yield return new WaitForSeconds(attackDuration);

        IsAttacking = false;

        yield return new WaitForSeconds(attackCooldown);

        canAttack = true;
    }

    private void CheckAndApplyDamage() 
    {
        if (attackPoint == null) return;

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);

        DamageData damageData = DamageData.Create(myHealth, damageAmount);

        bool hitAnything = false;

        foreach (Collider2D enemy in hitEnemies)
        {
            DamageableResources enemyTarget = enemy.GetComponent<DamageableResources>();

            if (enemyTarget != null)
            {

                enemyTarget.GetDamage(damageData);

                hitAnything = true;
            }
        }

        if (hitAnything && CameraShake.Instance != null)
        {
            CameraShake.Instance.Shake(0.12f, 0.08f);
        }
    }



    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }

}

