using UnityEngine;
using UnityEngine.UI;

public class BossHealthUI : MonoBehaviour
{
    [SerializeField] private Slider bossHealthSlider;
    [SerializeField] private DamageableResources bossResources;

    private void Start()
    {
        if (bossResources != null)
        {
            if (bossHealthSlider != null)
            {
                bossHealthSlider.maxValue = bossResources.MaxValue;
                bossHealthSlider.value = bossResources.Value;
            }

            bossResources.OnDamage += UpdateBossUI;
        }
    }

    private void OnDestroy()
    {
        if (bossResources != null)
        {
            bossResources.OnDamage -= UpdateBossUI;
        }
    }

    private void UpdateBossUI(DamageResultData data)
    {
        if (bossHealthSlider == null || bossResources == null) return;

        bossHealthSlider.value = bossResources.Value;

        if (bossResources.IsDestroyed)
        {
            gameObject.SetActive(false);
        }
    }
}