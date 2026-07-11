using UnityEngine;

[CreateAssetMenu(fileName = "DamageableResourceSO", menuName = "SO/DamageableResourceSO")]

public class DamageableResourceSO : ScriptableObject
{
    [field: SerializeField] public int maxValue { get; private set; }
    [field: SerializeField] public int minValue { get; private set; }
    [field: SerializeField] public int startValue { get; private set; }
}
