using UnityEngine;

public class EnemyState : EntityState
{
    protected Enemy enemy;
    public EnemyState(Enemy enemy, StateMachine stateMachine, string animName) : base(stateMachine, animName)
    {
        anim = enemy.anim;
        rb = enemy.rb;

        this.enemy = enemy;
    }

    public override void Update()
    {
        base.Update();

        float battleAnimSpeedMultiplier = enemy.battleMoveSpeed / enemy.moveSpeed;
        anim.SetFloat("xVelocity", rb.linearVelocity.x);
        anim.SetFloat("battleAnimSpeedMultiplier", battleAnimSpeedMultiplier);
    }
}
