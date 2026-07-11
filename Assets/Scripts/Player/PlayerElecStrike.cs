using System.Collections;
using UnityEngine;

public class PlayerElecStrike : MonoBehaviour
{
    [Header("데미지 설정")]
    [SerializeField] private int damageAmount = 10;

    [Header("애니메이션 시간 설정")]
    [SerializeField] private float animationDuration = 0.5f;

    private Health myHealth;

    private void Awake()
    {
        myHealth = GetComponent<Health>();
    }

    private void OnEnable()
    {
        StartCoroutine(Delete());
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            DamageableResources enemyTarget = collision.GetComponent<DamageableResources>();

            if (enemyTarget != null)
            {
                DamageData damageData = DamageData.Create(myHealth, damageAmount);
                enemyTarget.GetDamage(damageData);

                if (CameraShake.Instance != null)
                {
                    CameraShake.Instance.Flash();
                }
            }
        }
    }

    private IEnumerator Delete()
    {
        yield return new WaitForSeconds(animationDuration);

        Destroy(gameObject);
    }
}
