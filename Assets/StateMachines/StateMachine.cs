using UnityEngine;

public class CharacterStateMachine<T> where T : class
{
    // this is a state reference 
    public State<T> _currentState { get; private set; }
    public void BeginState(State<T> _startState)
    {
        _currentState = _startState;
        _currentState.OnEnter();
    }

    public void ChangeStateTo(State<T> actor)
    {
        _currentState.OnExit();
        _currentState = actor;
        _currentState.OnEnter();
    }
}
