using UnityEngine;

public class Skill3 : MonoBehaviour
{
    private Health myHealth;
    private void Start()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.FinalSkill3);
        }
        Destroy(gameObject,0.833f);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
           

            DamageableResources playerTarget = collision.GetComponent<DamageableResources>();

            if (playerTarget != null)
            {
                DamageData damageData = DamageData.Create(myHealth, 80);
                playerTarget.GetDamage(damageData);

                if (CameraShake.Instance != null)
                {
                    CameraShake.Instance.Flash();
                    CameraShake.Instance.Shake(0.96f, 0.64f);
                }

            }
        }
    }
}
