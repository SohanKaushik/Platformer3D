using UnityEngine;

public class DoomState : State<Collosal>
{
    public DoomState(Collosal collosal) : base(collosal) { }

    public override void OnEnter()
    {
        
    }

    public override void OnExit()
    {
    }

    public override void PhysicsUpdate()
    {
    }

    public override void Update()
    {
        _actor.meow += Vector2.right * 0.1f;
    }
}
