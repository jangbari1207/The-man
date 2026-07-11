using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [SerializeField] private Slider healthSlider;
    [SerializeField] private DamageableResources playerResources;

    private void Start()
    {
        if (playerResources != null)
        {
            
            if (healthSlider != null)
            {
                healthSlider.maxValue = playerResources.MaxValue;
                healthSlider.value = playerResources.Value;
            }

            
            playerResources.OnDamage += UpdateHealthUI;
        }
    }

    private void OnDestroy()
    {
       
        if (playerResources != null)
        {
            playerResources.OnDamage -= UpdateHealthUI;
        }
    }

   
    private void UpdateHealthUI(DamageResultData data)
    {
        if (healthSlider == null || playerResources == null) return;

       
        healthSlider.maxValue = playerResources.MaxValue;
        healthSlider.value = playerResources.Value;
    }

    
    public void ResetUI()
    {
        if (healthSlider == null || playerResources == null) return;

        healthSlider.value = playerResources.MaxValue;
    }
}
