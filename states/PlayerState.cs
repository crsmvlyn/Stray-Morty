using UnityEngine;

public abstract class PlayerState : EntityState
{
    
    protected Player player;
    protected PlayerInputSet input;
    
    public PlayerState(StateMachine stateMachine, string animName, Player player) :base(stateMachine, animName)
    {
        this.player = player;

        anim = player.anim;
        rb = player.rb;
        input = player.input;
    }

    public override void Update()
    {
        base.Update();
        anim.SetFloat("yVelocity", rb.linearVelocity.y);
    }
}
