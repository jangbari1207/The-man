using UnityEngine;

public class DamageTextManager : MonoBehaviour
{
    public static DamageTextManager Instance;

    [SerializeField] private GameObject damageTextPrefab;
    [SerializeField] private Canvas worldCanvas;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void SpawnDamageText(Vector3 position, int damage)
    {
        if (damageTextPrefab == null || worldCanvas == null) return;

        GameObject popup = Instantiate(damageTextPrefab, position, Quaternion.identity, worldCanvas.transform);

        DamageText damageTextScript = popup.GetComponent<DamageText>();
        if (damageTextScript != null)
        {
            damageTextScript.Setup(damage);
        }
    }
}