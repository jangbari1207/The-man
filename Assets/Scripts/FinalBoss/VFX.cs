using System.Collections;
using UnityEngine;

public class VFX : MonoBehaviour
{
    [SerializeField] private float lifeTime = 7f;      
    [SerializeField] private float shrinkDuration = 4f;
    [SerializeField] private GameObject portal;

    private void Start()
    {
        StartCoroutine(ShrinkAndDestroy());
    }

    private IEnumerator ShrinkAndDestroy()
    {
        yield return new WaitForSeconds(lifeTime - shrinkDuration);
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.FinalVFX);
        }
        Vector3 initialScale = transform.localScale;
        float elapsedTime = 0f;

        while (elapsedTime < shrinkDuration)
        {
            elapsedTime += Time.deltaTime;

            transform.localScale = Vector3.Lerp(initialScale, Vector3.zero, elapsedTime / shrinkDuration);

            yield return null; 
        }
        portal.SetActive(true);
        Destroy(gameObject);
    }
}