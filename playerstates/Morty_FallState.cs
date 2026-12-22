using UnityEngine;

public class Morty_FallState : Morty_AirState
{
    public Morty_FallState(StateMachine stateMachine, string animName, Player player) : base(stateMachine, animName, player)
    {
    }

    public override void Update()
    {
        base.Update();

        if (player.groundDetected)
        { 
            stateMachine.ChangeState(player.idleState);
        }
    }
}
