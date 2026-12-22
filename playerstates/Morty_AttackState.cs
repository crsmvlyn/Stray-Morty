using UnityEngine;

public class Morty_AttackState : PlayerState
{
    public Morty_AttackState(StateMachine stateMachine, string animName, Player player) : base(stateMachine, animName, player)
    {
    }

    public override void Update()
    {
        base.Update();
        HandleAttackVelocity();

        if (triggerCalled)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }

    private void HandleAttackVelocity()
    {
        player.SetVelocity(0, rb.linearVelocity.y);
    }
}
