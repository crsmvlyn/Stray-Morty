using UnityEngine;

public class Enemy : Entity
{
    public float moveSpeed = 5f;

    [SerializeField] private LayerMask WhatIsPlayer;
    [SerializeField] private float playerDetectionDistance;
    [SerializeField] private Transform playerCheck;

    [Header("battle details")]
    public float attackDistance;
    public float battleMoveSpeed = 3f;
    public float battleDuration = 5f;
    public float idleTime = 2;
    public float retreatDistance = 1;
    public float attackTime = 2;
    public Vector2 retratVelocity;

    public Enemy_AttackState attackState;
    public Enemy_MoveState moveState;
    public Enemy_IdleState IdleState;
    public Enemy_BattleState battleState;
    public Enemy_DieState dieState;
    
    public float gameTime;
    public float lastTimeWasInBattle;

    protected override void Awake()
    {
        base.Awake();

        WhatIsPlayer = LayerMask.GetMask("player");
    }
    protected override void Update()
    {
        base.Update();
        gameTime = Time.time;
    }

    public override void EntityDeath()
    {
        base.EntityDeath();
        stateMachine.ChangeState(dieState);
    }
    public bool gameTımeIsOver()
    {
        if(gameTime > (lastTimeWasInBattle + battleDuration))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public RaycastHit2D PlayerDetection()
    {
        RaycastHit2D hit = Physics2D.Raycast(playerCheck.position, Vector2.right * facingDir, playerDetectionDistance, WhatIsPlayer | whatIsGround);

        if(hit.collider == null || hit.collider.gameObject.layer != LayerMask.NameToLayer("player"))
        {
            return default;
        }

        return hit;
    }

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        Gizmos.color = Color.yellow;

        Gizmos.DrawLine(playerCheck.position, new Vector3(playerCheck.position.x + (facingDir * playerDetectionDistance), playerCheck.position.y));

        Gizmos.color = Color.blue;

        Gizmos.DrawLine(playerCheck.position, new Vector3(playerCheck.position.x + (facingDir * attackDistance), playerCheck.position.y));
        Gizmos.color = Color.red;

        Gizmos.DrawLine(playerCheck.position, new Vector3(playerCheck.position.x + (facingDir * retreatDistance), playerCheck.position.y));
    }
}
