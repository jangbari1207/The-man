using UnityEngine;

public class BossWall : MonoBehaviour
{
    private void Update()
    {
        if (Boss1HitDead.Instance != null &&
            Boss1HitDead.Instance.isDead)
        {
            gameObject.SetActive(false);
        }

        if (Boss2HitDead.Instance != null &&
            Boss2HitDead.Instance.isDead)
        {
            gameObject.SetActive(false);
        }
    }
}
