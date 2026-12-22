using UnityEngine;

public class Morty_GroundedState : PlayerState
{
    public Morty_GroundedState(StateMachine stateMachine, string animName, Player player) : base(stateMachine, animName, player)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.alreadyJumped = false;
    }

    public override void Update()
    {
        base.Update();


        if(rb.linearVelocity.y < 0)
        {
            stateMachine.ChangeState(player.fallState);
        }

        if (input.Morty.jump.WasPerformedThisFrame())
        {
            player.alreadyJumped =true;
            stateMachine.ChangeState(player.jumpState);
            
        }

        if (input.Morty.attack.WasPerformedThisFrame())
        {
            stateMachine.ChangeState(player.attackState);
        }
    }
}
