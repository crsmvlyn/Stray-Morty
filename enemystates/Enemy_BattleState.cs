using System.Reflection.PortableExecutable;
using Unity.Mathematics;
using UnityEngine;

public class Enemy_BattleState : EnemyState
{
    public Enemy_BattleState(Enemy enemy, StateMachine stateMachine, string animName) : base(enemy, stateMachine, animName)
    {
    }
    private bool firstHit = true;
    private Transform player;
       
    public override void Enter()
    {
        base.Enter();

        if(player == null)
            player = enemy.PlayerDetection().transform;

        
        enemy.stateTimer = enemy.attackTime;
    }

    public override void Update()
    {
        base.Update();

        if(enemy.PlayerDetection())
        {
            enemy.lastTimeWasInBattle = Time.time;
        }

        if (enemy.gameTımeIsOver())
        {
            stateMachine.ChangeState(enemy.IdleState);
        }

        if (shouldRetrat())
        {
            rb.linearVelocity = new Vector2(enemy.retratVelocity.x * -DirectionToPlayer() * 0.7f, rb.linearVelocity.y);
            enemy.HandleFlip(DirectionToPlayer());
            return;
        }


        if (InAttackRange() && enemy.PlayerDetection())
        {
            if (firstHit) 
            {
                stateMachine.ChangeState(enemy.attackState);
                firstHit = false;
            }
                
            enemy.beginTimer();
            if (enemy.stateTimer < 0)
                stateMachine.ChangeState(enemy.attackState);
            else
            {
                enemy.SetVelocity(0, rb.linearVelocity.y);
            }
        }

        else
            enemy.SetVelocity(enemy.battleMoveSpeed * DirectionToPlayer(), rb.linearVelocity.y);
        
    }
    
    private bool InAttackRange() => enemy.attackDistance > DistanceToPlayer();    
    private bool shouldRetrat() => DistanceToPlayer() < enemy.retreatDistance;
    private float DistanceToPlayer()
    {
        if (player == null) return float.MaxValue;

        return Mathf.Abs(player.position.x - enemy.transform.position.x);
    }
    
    private int DirectionToPlayer()
    {
        if(player == null) return 0;
        return player.position.x > enemy.transform.position.x ? 1 : -1;
    }

}
