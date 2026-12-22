using UnityEngine;

public class Morty_MoveState : Morty_GroundedState
{
    public Morty_MoveState(StateMachine stateMachine, string stateName, Player player) : base(stateMachine, stateName, player)
    {
    }

    

    
    public override void Update()
    {
        base.Update();

        player.SetVelocity(player.movespeed * player.moveinput.x, rb.linearVelocity.y);

        
        if (player.moveinput.x == 0)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }
}
