using UnityEngine;

public class Enemy_DieState : EnemyState
{
    public Enemy_DieState(Enemy enemy, StateMachine stateMachine, string animName) : base(enemy, stateMachine, animName)
    {

    }
    public override void Enter()
    {
        base.Enter();

        if (enemy.rb != null)
        {
            enemy.rb.linearVelocity = new Vector2(0f, enemy.rb.linearVelocity.y);
        }
    }

}

