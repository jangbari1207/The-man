using UnityEngine;

public class BossRoomTrigger : MonoBehaviour
{
    [SerializeField] private Boss1Move boss1;
    [SerializeField] private Boss2Move boss2;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (boss1 != null)
        {
            boss1.EnableDetect();
        }

        if (boss2 != null)
        {
            boss2.EnableDetect();
        }
    }
}