using UnityEngine;

public class PlayerFireball : MonoBehaviour
{
    private Rigidbody2D rb;

    [Header("데미지 설정")]
    [SerializeField] private int damageAmount = 10;

    [Header("이펙트 설정")]
   
    [SerializeField] private GameObject explosionEffectPrefab;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

      
        Invoke(nameof(ExplodeAndDestroy), 2f);
    }

    public void Launch(Vector2 direction, float speed)
    {
        if (rb != null)
        {
            rb.linearVelocity = direction * speed;
        }

       
        if (direction.x < 0)
            transform.localScale = new Vector3(-1f, 1f, 1f);
        else
            transform.localScale = new Vector3(1f, 1f, 1f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
       
        if (collision.gameObject.CompareTag("Enemy"))
        {
            DamageableResources enemyTarget = collision.GetComponent<DamageableResources>();

            if (enemyTarget != null)
            {
                
                DamageData damageData = DamageData.Create(null, damageAmount);
                enemyTarget.GetDamage(damageData);

                if (CameraShake.Instance != null)
                {
                    CameraShake.Instance.Shake(0.12f, 0.08f);
                }
            }

            
            
            ExplodeAndDestroy();
        }
    }

    
    private void ExplodeAndDestroy()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.FireBallBomb);
        }
       
        if (explosionEffectPrefab != null)
        {
           
            GameObject effect = Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);

           
            Destroy(effect, 1.5f);
        }

       
        Destroy(gameObject);
    }
}