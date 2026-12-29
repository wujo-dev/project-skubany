using System;
using UnityEngine;

public abstract class AStateMachine : MonoBehaviour
{
    public IState CurrentState { get; private set; }

    public event Action<IState> OnStateChanged;

    protected void SwitchState(IState state)
    {
        CurrentState?.End();

        CurrentState = state;
        OnStateChanged?.Invoke(CurrentState);

        CurrentState.Start();
    }

    private void Update()
    {
        CurrentState?.Update();
    }
}
