using System;
using UnityEngine;
using _Scripts.HealthSystem;

public class Health : DamageableResources, IRecoverable
{
    public event Action<RecoverResultData> OnRecover;

   
    private void Start()
    {
        
        if (gameObject.CompareTag("Player"))
        {
            
            OnDamage += ShakeCameraOnPlayerHit;
        }
    }

   
    private void ShakeCameraOnPlayerHit(DamageResultData data)
    {
        if (CameraShake.Instance != null)
        {
           
            CameraShake.Instance.Shake(0.2f, 0.15f);
        }
    }
  
    public virtual void Recover(RecoverData data)
    {
        if (IsDestroyed) return;

        int recoverValue = data.recoverValue;
        Health giver = data.giver;

        int lastValue = Value;
        Value += recoverValue;
        int calcValue = Value;
        bool hasRecover = lastValue < calcValue;

        if (hasRecover)
        {
            Debug.Log($"{recoverValue}만큼 체력이 회복되었습니다. 현재 체력 : {calcValue}");
            RecoverResultData resultData = RecoverResultData.Create(giver, recoverValue, Value);
            OnRecover?.Invoke(resultData);
        }
    }

    [ContextMenu("Recover")]
    public void Recover()
    {
        RecoverData data = RecoverData.Create(null, 1);
        if (IsDestroyed) return;

        int recoverValue = data.recoverValue;

        int lastValue = Value;
        Value += recoverValue;
        int calcValue = Value;
        bool hasRecover = lastValue < calcValue;

        if (hasRecover)
        {
            RecoverResultData resultData = RecoverResultData.Create(data.giver, recoverValue, calcValue);
            OnRecover?.Invoke(resultData);
        }
    }

 
    private void OnDestroy()
    {
        OnDamage -= ShakeCameraOnPlayerHit;
    }
}