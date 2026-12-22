using Unity.VisualScripting;
using UnityEngine;

public class Morty_AirState : PlayerState
{
    public Morty_AirState(StateMachine stateMachine, string animName, Player player) : base(stateMachine, animName, player)
    {
    }

    
    public override void Update()
    {
        base.Update();

        if(player.moveinput.x != 0)
        {
            player.SetVelocity(player.moveinput.x * player.movespeed, rb.linearVelocity.y);
        }
        if(player.alreadyJumped && input.Morty.jump.WasPerformedThisFrame())
        {
            player.alreadyJumped = false;
            stateMachine.ChangeState(player.jumpState);
        }
    }
}
