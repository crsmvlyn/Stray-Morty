using UnityEngine;

public class Morty_IdleState : Morty_GroundedState
{
    public Morty_IdleState(StateMachine stateMachine, string stateName, Player player) : base(stateMachine, stateName, player)
    {
    }

    public override void Enter()
    {
        base.Enter();

        player.SetVelocity(0, rb.linearVelocity.y);
    }
    public override void Update()
    {
        base.Update();



        if (player.moveinput.x != 0)
        {
            stateMachine.ChangeState(player.moveState);
        }
    }
}
