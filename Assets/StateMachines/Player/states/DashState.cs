using UnityEngine;

public class DashState : State<Player>
{
    public DashState(Player actor) : base(actor)
    {
    }

    public override void OnEnter()
    {
    }

    public override void OnExit()
    {
        throw new System.NotImplementedException();
    }

    public override void PhysicsUpdate()
    {
        throw new System.NotImplementedException();
    }

    public override void Update()
    {
        Debug.Log("Dash State Entered");
    }
}
