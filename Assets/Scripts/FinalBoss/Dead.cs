using UnityEngine;

public class Dead : MonoBehaviour
{
  
    private Collider2D myCollider;
    private Rigidbody2D rb;
    private Health myHealth;

    private bool isDead = false;
    [SerializeField] private Transform player;
    [SerializeField] private GameObject DieVFX;
    private void Awake()
    {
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
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.FinalHit);
        }
        if (myHealth.IsDestroyed)
        {
            Die();
        }
       
    }
   
    private void Die()
    {
        isDead = true;

        if (myCollider != null) myCollider.enabled = false;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        Debug.Log($"<color=yellow>{gameObject.name}가 사망하여 파괴됩니다.</color>");
        DieVFX.SetActive(true);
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
