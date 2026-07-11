using System;
using UnityEngine;

public class DamageableResources : MonoBehaviour
{
    [SerializeField] private DamageableResourceSO _data;
    [field: SerializeField] public int MaxValue { get; private set; }
    [field: SerializeField] public int MinValue { get; private set; }
    public int Value
    {
        get
        {
            return _value;
        }
        set
        {
            _value = Mathf.Clamp(value, MinValue, MaxValue);

           
            if (HpManager.Instance != null && this.gameObject.CompareTag("Player"))
            {
                HpManager.Instance.PlayerCurrentHealth = _value;
            }
        }
    }
    public bool IsDestroyed
    {
        get
        {
            return _value <= MinValue;
        }
    }

    public bool IsDamageable { get; private set; } = true;

    public event Action<DamageResultData> OnDamage;
    public event Action<DamageData> OnHit;

    [SerializeField] private int _value;

    protected virtual void Awake()
    {
        Initialize();
        OnDamage += (data) => Debug.Log($"<color=red>{this.gameObject}가 {data.giver}로부터 {data.damage}만큼 대미지를 받았습니다!</color>");
    }

    public void Initialize()
    {
        MaxValue = _data.maxValue;
        MinValue = _data.minValue;

        
        if (this.gameObject.CompareTag("Player") && HpManager.Instance != null && HpManager.Instance.PlayerCurrentHealth != -1)
        {
            _value = HpManager.Instance.PlayerCurrentHealth; ;
        }
        else
        {
        
            _value = _data.startValue; ;
        }
    }

    public int GetValue()
    {
        return _value;
    }

    public void SetDamageable(bool value)
    {
        IsDamageable = value;
    }


    public virtual void GetDamage(DamageData data)
    {
        if (this.gameObject.CompareTag("Enemy") && Boss3Skill.instance != null && Boss3Skill.instance.isDefending)
        {
            Debug.Log($" {this.gameObject.name}: 방어막 작동 중이라 모든 대미지 처리를 무시합니다.");
            return; 
        }

        DamageData damagedata = data;
        OnHit?.Invoke(damagedata);
        int damage = data.damage;
        Health giver = data.giver;

        if (IsDestroyed || !IsDamageable) return;
        int listValue = Value;
        Value -= damage;

        // [수정] 데미지를 입어 체력이 바뀔 때마다 GameManager에 현재 체력을 실시간으로 저장합니다.
        if (HpManager.Instance != null && this.gameObject.CompareTag("Player"))
        {
            HpManager.Instance.PlayerCurrentHealth = Value;
        }

        int calcValue = Value;
        bool hasDamage = listValue > calcValue;

        if (hasDamage)
        {
            DamageResultData resultData = DamageResultData.Create(giver, damage, Value);
            OnDamage?.Invoke(resultData);

            if (DamageTextManager.Instance != null)
            {
                DamageTextManager.Instance.SpawnDamageText(transform.position + Vector3.up * 1.5f, damage);
            }
        }
    }
}