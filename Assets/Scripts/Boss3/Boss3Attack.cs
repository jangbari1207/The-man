
using UnityEngine;

public class Boss3Attack : MonoBehaviour
{
    private Health myHealth;
    [SerializeField] private int damageAmount = 10;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRange = 0.6f;
    [SerializeField] private LayerMask playerLayer;
    private Animator ani;
    private Boss3Move move;

 

    private void Awake()
    {
            
        ani = GetComponent<Animator>();
        myHealth = GetComponent<Health>();
        move = GetComponent<Boss3Move>();
    }
   
    public void CheckAndApplyDamage()
    {
        if (attackPoint == null) return;

        Collider2D[] hitPlayer = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, playerLayer);
        DamageData damageData = DamageData.Create(myHealth, damageAmount);
        bool hitAnything = false;

        foreach (Collider2D Player in hitPlayer)
        {
            DamageableResources PlayerTarget = Player.GetComponent<DamageableResources>();

            if (PlayerTarget != null)
            {
                PlayerTarget.GetDamage(damageData);
                hitAnything = true;
            }
        }

        if (hitAnything && CameraShake.Instance != null)
        {
            CameraShake.Instance.Flash();
        }
    }
    public void PlayAttackSound()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.NinjaAttack);
        }
    }
    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
