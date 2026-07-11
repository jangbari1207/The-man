using _Scripts.HealthSystem;
using System;

public interface IRecoverable 
{
    public event Action<RecoverResultData> OnRecover;
    public void Recover(RecoverData recoverValue);
}
