
using UnityEngine;

public class Skill2 : MonoBehaviour
{
    private Health myHealth;

    private void Start()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.FinalSkill2);
        }
        Destroy(gameObject, 1.333f);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            

            DamageableResources playerTarget = collision.GetComponent<DamageableResources>();

            if (playerTarget != null)
            {
                DamageData damageData = DamageData.Create(myHealth, 50);
                playerTarget.GetDamage(damageData);

                if (CameraShake.Instance != null)
                {
                    CameraShake.Instance.Flash();
                    CameraShake.Instance.Shake(0.96f, 0.64f);
                }

            }
            Destroy(gameObject,1.333f);
        }
    }
}

