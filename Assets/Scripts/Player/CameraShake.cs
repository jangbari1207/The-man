using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI; 
using System.Collections;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    
    private CinemachineImpulseSource impulseSource;

    [Header("Damage Flash Settings")]
    [SerializeField] private Image damageFlashImage; 
    [SerializeField] private float flashDuration = 0.2f; 
    [SerializeField] private float maxAlpha = 0.4f; 

    private Coroutine flashCoroutine;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

       
        impulseSource = GetComponent<CinemachineImpulseSource>();

       
        if (impulseSource == null)
        {
            impulseSource = gameObject.AddComponent<CinemachineImpulseSource>();
        }

        
        if (damageFlashImage != null)
        {
            Color c = damageFlashImage.color;
            c.a = 0f;
            damageFlashImage.color = c;
            damageFlashImage.gameObject.SetActive(false);
        }
    }

    
    public void Shake(float duration, float magnitude)
    {
        if (impulseSource != null)
        {
           
            impulseSource.DefaultVelocity = new Vector3(magnitude, magnitude, 0f);
            impulseSource.GenerateImpulse();
        }
    }

    
    public void Flash()
    {
        if (damageFlashImage != null)
        {
            if (flashCoroutine != null) StopCoroutine(flashCoroutine);
            flashCoroutine = StartCoroutine(FlashRoutine());
        }
    }

    private IEnumerator FlashRoutine()
    {
        damageFlashImage.gameObject.SetActive(true);
        Color c = damageFlashImage.color;

        
        float elapsed = 0f;
        float halfDuration = flashDuration * 0.2f;
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            c.a = Mathf.Lerp(0f, maxAlpha, elapsed / halfDuration);
            damageFlashImage.color = c;
            yield return null;
        }

        
        elapsed = 0f;
        float fadeDuration = flashDuration * 0.8f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            c.a = Mathf.Lerp(maxAlpha, 0f, elapsed / fadeDuration);
            damageFlashImage.color = c;
            yield return null;
        }

        c.a = 0f;
        damageFlashImage.color = c;
        damageFlashImage.gameObject.SetActive(false);
    }
}