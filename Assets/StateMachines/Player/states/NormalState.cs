using UnityEngine;

public class NormalState : State<Player>
{
    private bool _jumpPressed;
    private float _speed;

    public NormalState(Player actor, float speed) : base(actor)
    {
        _speed = speed;
    }

    public override void OnEnter()
    { }

    public override void OnExit()
    {
        
    }

    public override void PhysicsUpdate()
    {

        // run 
        var target = _actor.GetDirecitonalAxis() * _speed;
        _actor._velocity = new Vector3(target.x, _actor._velocity.y, target.z);

       if (_jumpPressed) {
            _jumpPressed = false;

            if (_actor.IsGrounded())
                 _actor._velocity.y = _actor._maxJumpVelocity;
        }


      
        // gravity
        var maxFall = -_actor.maxVelocity;
        var mult = (_actor._velocity.y < 0f) ? 1f : 0.5f;
        Debug.Log(mult);
        _actor._velocity.y = Mathf.MoveTowards(_actor._velocity.y, maxFall, mult * Mathf.Abs(_actor._gravity) * Time.fixedDeltaTime);
    }

    public override void Update()
    {
        if (Input.GetButtonDown("Jump")) {
            _jumpPressed = true;
        }
    }
}
