using UnityEngine;

public class Collosal : Actor
{
    private CharacterStateMachine<Collosal> _stateMachine;
    public Vector2 meow;

    // states
    private DoomState _doomState;
    //...

    protected override void Awake()
    {
        base.Awake();
        _stateMachine = new CharacterStateMachine<Collosal>();
        _doomState = new DoomState(this);
    }

    private void Start()
    {
        _stateMachine.BeginState(_doomState);
    }

    void Update()
    {
        move(meow * Time.deltaTime);
        _stateMachine._currentState.Update();
    }
}
