using UnityEngine;

public class Enemy_IdleState : Enemy_GroundedState
{
  
    public Enemy_IdleState(Enemy enemy, StateMachine stateMachine, string animName) : base(enemy, stateMachine, animName)
    {
        
    }
    
    public override void Enter()
    {
        base.Enter();
        enemy.stateTimer = enemy.idleTime;
        enemy.SetVelocity(0, rb.linearVelocity.y);
        
    }

    public override void Update()
    {
        base.Update();
        enemy.beginTimer();
        if (enemy.stateTimer < 0)
        {
            stateMachine.ChangeState(enemy.moveState);
        }
    }
}
