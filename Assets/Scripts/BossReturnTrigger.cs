using UnityEngine;

public class BossReturnTrigger : MonoBehaviour
{
    [SerializeField] private Transform boss;
    [SerializeField] private Transform returnPoint;

    private Rigidbody2D bossRb;

    private void Awake()
    {
        if (boss != null)
        {
            bossRb = boss.GetComponent<Rigidbody2D>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (boss == null)
            return;

        if (other.transform != boss && !other.transform.IsChildOf(boss))
            return;

        ReturnBoss();
    }

    private void ReturnBoss()
    {
        if (bossRb != null)
        {
            bossRb.linearVelocity = Vector2.zero;
        }

        if (returnPoint != null)
        {
            boss.position = returnPoint.position;
        }
    }
}