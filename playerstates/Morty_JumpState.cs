using UnityEngine;

public class Morty_JumpState : Morty_AirState
{
    public Morty_JumpState(StateMachine stateMachine, string animName, Player player) : base(stateMachine, animName, player)
    {
    }

    public override void Enter()
    {
        base.Enter();
        

        player.SetVelocity(rb.linearVelocity.x, player.jumpForce);
        
    }
    public override void Update()
    {
        base.Update();
        

        if (rb.linearVelocity.y < 0)
        {
            stateMachine.ChangeState(player.fallState);
        }
    }

    
}
