using UnityEngine;

public class Boss1Attack : MonoBehaviour
{
    private Health myHealth;
    [SerializeField] private int damageAmount = 10;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRange = 0.6f;
    [SerializeField] private LayerMask playerLayer;
    
    private void Awake()
    {
        myHealth = GetComponent<Health>();
    }
    public void PlayAttackSound()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.Boss1Attack);
        }
    }
    public void CheckAndApplyDamage()
    {
        if (attackPoint == null) return;

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, playerLayer);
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
            CameraShake.Instance.Flash();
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