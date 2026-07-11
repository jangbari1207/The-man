
using UnityEngine;

public class Skill1 : MonoBehaviour
{
    private Transform player;
    private Rigidbody2D rb;
    private float speed = 12f;
    private float directionToPlayer;
    private Health myHealth;
    [SerializeField] private GameObject effect;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.Find("Player").transform;
    }
    private void Start()
    {
        directionToPlayer = player.position.x < transform.position.x ? -1f : 1f;
        if (directionToPlayer < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        if (directionToPlayer > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        Move(directionToPlayer);

        if(gameObject!=null)
        Destroy(gameObject, 3.09f);
    }
    private void Move(float dir)
    {
        rb.linearVelocity = new Vector2(dir * speed, rb.linearVelocity.y);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
          

            DamageableResources playerTarget = collision.GetComponent<DamageableResources>();

            if (playerTarget != null)
            {
                DamageData damageData = DamageData.Create(myHealth, 30);
                playerTarget.GetDamage(damageData);

                if (CameraShake.Instance != null)
                {
                    CameraShake.Instance.Flash();
                    CameraShake.Instance.Shake(0.96f, 0.64f);
                }

            }
            Instantiate(effect, transform.position, Quaternion.identity);
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySfx(SoundManager.SfxType.FinalSkill1Bomb);
            }
            Destroy(gameObject);
        }
    }
}
