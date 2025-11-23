using UnityEngine;

public abstract class State <T> where T : class
{
    // character reference
    protected T _actor;

    public State(T actor)
    {
        _actor = actor;
    }

    public abstract void OnEnter();

    public abstract void Update();

    public abstract void PhysicsUpdate();

    public abstract void OnExit();
}
