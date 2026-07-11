using UnityEngine;

public class FireBall : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float speed = 7f;

    // 💥 폭발 이펙트 프리팹을 할당할 변수 추가
    [SerializeField] private GameObject explosionEffectPrefab;

    private Rigidbody2D rb;
    private Vector2 moveDir;
    private Health myHealth;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        myHealth = GetComponent<Health>();
    }

    private void OnEnable()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }

        if (player != null)
        {
            Vector2 targetDir = (Vector2)player.position - (Vector2)transform.position;
            moveDir = targetDir.normalized;
            rb.linearVelocity = moveDir * speed;
           
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 땅이나 플레이어에 부딪혔을 때 '폭발 이펙트' 생성 후 풀로 복귀
        if (collision.gameObject.CompareTag("Ground"))
        {
            SpawnExplosionEffect();
            ReturnToPool();
        }
        else if (collision.gameObject.CompareTag("Player"))
        {
           

            DamageableResources playerTarget = collision.GetComponent<DamageableResources>();

            if (playerTarget != null)
            {
                DamageData damageData = DamageData.Create(myHealth, 5);
                playerTarget.GetDamage(damageData);

                if (CameraShake.Instance != null)
                {
                    CameraShake.Instance.Flash();
                }
            }

            SpawnExplosionEffect();
            ReturnToPool();
        }
    }

    private void OnDisable()
    {
        rb.linearVelocity = Vector2.zero;
    }

    // 💥 이펙트를 생성하는 메서드
    private void SpawnExplosionEffect()
    {
        if (explosionEffectPrefab != null)
        {
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySfx(SoundManager.SfxType.Boss1SkillBomb);
            }
            // 파이어볼의 현재 위치와 회전값으로 이펙트 생성
            Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
        }
    }

    private void ReturnToPool()
    {
        gameObject.SetActive(false);
        BossSkill.instance.firePool.Push(gameObject);
    }
}