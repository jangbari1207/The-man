using UnityEngine;
using System.Collections;

public class Boss2Attack : MonoBehaviour
{
    private Health myHealth;
    [SerializeField] private int damageAmount = 10;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRange = 0.6f;
    [SerializeField] private LayerMask playerLayer;
    private Animator ani;
    private Boss2Move move;

    [Header("--- Energy Ball Settings ---")]
    [SerializeField] private GameObject energyBallPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireCooldown = 7f;
    [SerializeField] private float ballSpeed = 8f;
    [SerializeField] private float spawnDelay = 0.5f;
    private float cooldownTimer = 0f;

    private void Awake()
    {
        ani = GetComponent<Animator>();
        myHealth = GetComponent<Health>();
        move = GetComponent<Boss2Move>();
        cooldownTimer = fireCooldown;
    }

    private void Update()
    {
        float detectRange = move != null ? move.FindRange : 8f;
        Collider2D playerCollider = Physics2D.OverlapCircle(transform.position, detectRange, playerLayer);

        if (playerCollider != null)
        {
            if (cooldownTimer > 0)
            {
                cooldownTimer -= Time.deltaTime;
            }
            else
            {
                StartCoroutine(FireEnergyBallWithDelay());
                cooldownTimer = fireCooldown;
            }
        }
    }
    public void PlayAttackSound()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.Boss2Attack);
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
        }
    }

    private IEnumerator FireEnergyBallWithDelay()
    {
        if (move != null)
        {
            move.SetAttacking(true);
        }

        ani.SetTrigger("Attack");

        yield return new WaitForSeconds(spawnDelay);

        if (energyBallPrefab == null)
        {
            if (move != null) move.SetAttacking(false);
            yield break;
        }

        Vector3 spawnPosition = firePoint != null ? firePoint.position : transform.position;
        GameObject energyBall = Instantiate(energyBallPrefab, spawnPosition, Quaternion.identity);
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.Boss2SkillSpawn);
        }
        ElecBall elecBallScript = energyBall.GetComponent<ElecBall>();
        if (elecBallScript != null)
        {
            Vector2 fireDirection = transform.localScale.x > 0 ? Vector2.right : Vector2.left;
            elecBallScript.Launch(fireDirection, ballSpeed);
        }

        yield return new WaitForSeconds(0.5f);

        if (move != null)
        {
            move.SetAttacking(false);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}