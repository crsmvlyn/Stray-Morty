using UnityEngine;

public abstract class EntityState
{
    protected StateMachine stateMachine;
    protected string animName;
    protected Animator anim;
    protected Rigidbody2D rb;
    protected bool triggerCalled;
    

    protected EntityState(StateMachine stateMachine, string animName)
    {
        this.stateMachine = stateMachine;
        this.animName = animName;
    }

    public virtual void Enter()
    {
        anim.SetBool(animName, true);
        triggerCalled = false;
    }

    public virtual void Update()
    {
        
    }

    public virtual void Exit()
    {
        anim.SetBool(animName, false);
    }

    public void CallTrigger()
    {
        triggerCalled = true;
    }

    
}
