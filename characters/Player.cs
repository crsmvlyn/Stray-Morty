using Unity.VisualScripting;
using UnityEngine;

public class Player : Entity
{
    
    public PlayerInputSet input { get; private set; }

    public Morty_IdleState idleState { get; private set; }

    public Morty_MoveState moveState { get; private set; }

    public Morty_JumpState jumpState { get; private set; }

    public Morty_FallState fallState { get; private set; }

    public Morty_AttackState attackState { get; private set; }

    public bool alreadyJumped = false;



    public Vector2 moveinput { get; private set; }

    [Header("Movement Details")]
    public float movespeed = 10f;
    
    public float jumpForce = 21f;

    protected override void Awake()
    {
        base.Awake();
        input = new PlayerInputSet();

        idleState = new Morty_IdleState(stateMachine, "idle", this);
        moveState = new Morty_MoveState(stateMachine, "move", this);
        jumpState = new Morty_JumpState(stateMachine, "jumpfall", this);
        fallState = new Morty_FallState(stateMachine, "jumpfall", this);
        attackState = new Morty_AttackState(stateMachine, "attack", this);
    }

    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(idleState);
    }

    private void OnEnable()
    {
        input.Enable();

        input.Morty.movement.performed += ctx => moveinput = ctx.ReadValue<Vector2>();
        input.Morty.movement.canceled += ctx => moveinput = Vector2.zero;

    }

    private void OnDisable()
    {
        input.Disable();
    }

    

}
