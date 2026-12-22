using NUnit.Framework.Constraints;
using UnityEngine;

public class Enemy_Mushroom : Enemy
{
    
    protected override void Awake()
    {
        base.Awake();

        IdleState = new Enemy_IdleState(this, stateMachine, "idle");
        moveState = new Enemy_MoveState(this, stateMachine, "move");
        attackState = new Enemy_AttackState(this, stateMachine, "attack");
        battleState = new Enemy_BattleState(this, stateMachine, "battle");
        dieState = new Enemy_DieState(this, stateMachine,"die");
    }
    
    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(IdleState);
    }
    
  
}
