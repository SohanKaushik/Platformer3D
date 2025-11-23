using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(InputAction))]
public class Player : Actor {

    // main
    [Header("Main")]
    private CharacterStateMachine<Player> _stateMachine;
    [SerializeField] private CinemachineCamera _camera;
    private CinemachineOrbitalFollow _orbit;

    [Header("Movement")]
    // variables
    [SerializeField] private float _footSpeed;
    public float maxVelocity;

    [Header("Jump")]
    [SerializeField] private float _jumpHeight;
    [SerializeField] private float _jumpDuration;


    [HideInInspector] public Vector3 _velocity;
    public Vector3 damn;

    // states
    private NormalState _normalState;
    private DashState _dashState;

    [HideInInspector] public float _gravity;
    [HideInInspector] public float _maxJumpVelocity;


    // tests
    public TMP_Text _text;
    public TMP_Text _grounded;

    protected override void Awake() {
        base.Awake();

        HideMouseCursor();

        _gravity = -(2 * _jumpHeight / Mathf.Pow(_jumpDuration, 2));
        _maxJumpVelocity = Mathf.Abs(_gravity) * _jumpDuration;


        _stateMachine = new CharacterStateMachine<Player>();
        _orbit = _camera.GetComponent<CinemachineOrbitalFollow>();

        print("Gravity: " + _gravity);
    }

    void Start()
    {
        _normalState = new NormalState (this, _footSpeed);
        _dashState = new DashState (this);
        _stateMachine.BeginState(_normalState);
    }
  
    public void Update()
    {
        var lookDelta = Mouse.current.delta.ReadValue();

        _text.SetText("Velocity: " + _velocity);
        _grounded.SetText("Grounded: " + IsGrounded());
        //_orbit.HorizontalAxis.Value += lookDelta.x * 0.2f;
        //_orbit.VerticalAxis.Value -= lookDelta.y * 0.2f;

        _stateMachine._currentState.Update();
    }

    private void FixedUpdate()
    {
        _stateMachine._currentState.PhysicsUpdate();

        move(_velocity * Time.deltaTime);

        // set facing
        if(GetDirecitonalAxis().magnitude > 0.001f) SetFacing(MoveDirection());
    }

    public bool IsGrounded() => controller.isGrounded;

    public Vector3 GetDirecitonalAxis()
    {
        var input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        Vector3 camforward = _camera.transform.forward;
        Vector3 camRight = _camera.transform.right;

        camforward.y = 0f;
        camRight.y = 0f;

        camforward.Normalize();
        camRight.Normalize();

        return camRight * input.x + camforward * input.y;
    }

    public Quaternion MoveDirection() {
        return Quaternion.LookRotation(GetDirecitonalAxis(), Vector3.up);
    }

    private void HideMouseCursor() {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnValidate() {
        _gravity = -(2 * _jumpHeight / Mathf.Pow(_jumpDuration, 2));
        _maxJumpVelocity = Mathf.Abs(_gravity) * _jumpDuration;
    }
}
