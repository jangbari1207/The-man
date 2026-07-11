using UnityEngine;

public class DeadZone : MonoBehaviour
{
    public Transform spawnPoint;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (playerRb != null)
            {
               
                playerRb.linearVelocity = Vector2.zero;
            }
            collision.gameObject.transform.position = spawnPoint.position;
            return;
        }
        if (collision.CompareTag("Enemy"))
        {
            // Boss1이면 리셋
            Boss1Move boss1 = collision.GetComponent<Boss1Move>();
            if (boss1 != null)
            {
                boss1.ResetBoss();
                return;
            }

            // Boss2이면 리셋
            Boss2Move boss2 = collision.GetComponent<Boss2Move>();
            if (boss2 != null)
            {
                boss2.ResetBoss();
                return;
            }

            // 일반 몬스터면 그냥 죽임
            if (StageManager.Instance != null)
            {
                StageManager.Instance.EnemyDead();
            }

            Destroy(collision.gameObject);
          
        }
    }
}
