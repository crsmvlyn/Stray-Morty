using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

public class Entity : MonoBehaviour
{
    public Animator anim { get; private set; }
    public Rigidbody2D rb { get; private set; }
    [SerializeField] private float wallCheckDistance;
    [SerializeField] private Transform primaryWallCheck;
    [SerializeField] private Transform secondaryWallCheck;
    public bool wallDetected { get; private set; }
    public bool groundDetected { get; private set; }
    public StateMachine stateMachine { get; private set; }
    public float facingDir = -1f;

    [SerializeField] protected LayerMask whatIsGround;

    public float stateTimer;

    public Transform groundCheck;
    public float distance = 1.2f;

    public bool isFacingRight = true;

    protected virtual void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        stateMachine = new StateMachine();
        whatIsGround = LayerMask.GetMask("Ground");
    }

    protected virtual void Start()
    {
        
    }

    protected virtual void Update()
    {
        stateMachine.UpdateActiveState();
        HandleCollisionDetection();

    }

    public void SetVelocity(float xVelocity, float yVelocity)
    {
        rb.linearVelocity = new Vector2(xVelocity, yVelocity);
        HandleFlip(xVelocity);
    }

    public void Flip()
    {
        transform.Rotate(0, 180, 0);
        isFacingRight = !isFacingRight;
        facingDir = facingDir * -1;
    }

    public void HandleFlip(float xVelocity)
    {
        if (isFacingRight && xVelocity < 0) Flip();
        else if (!isFacingRight && xVelocity > 0) Flip();
    }

    public void CallTrigger()
    {
        stateMachine.currentState.CallTrigger();
    }

    public void HandleCollisionDetection() 
    {
        groundDetected = Physics2D.Raycast(groundCheck.position, Vector2.down, distance, whatIsGround);


        if (secondaryWallCheck != null)
        {
            wallDetected = Physics2D.Raycast(primaryWallCheck.position, Vector2.right * facingDir, wallCheckDistance, whatIsGround)
                        || Physics2D.Raycast(secondaryWallCheck.position, Vector2.right * facingDir, wallCheckDistance, whatIsGround);
        }
        else
            wallDetected = Physics2D.Raycast(primaryWallCheck.position, Vector2.right * facingDir, wallCheckDistance, whatIsGround);

    }
    protected virtual void OnDrawGizmos()
    {
        Gizmos.DrawLine(groundCheck.position, groundCheck.position + new Vector3(0, -distance));
        Gizmos.DrawLine(primaryWallCheck.position, primaryWallCheck.position + new Vector3(wallCheckDistance * facingDir, 0));

        if (secondaryWallCheck != null)
            Gizmos.DrawLine(secondaryWallCheck.position, secondaryWallCheck.position + new Vector3(wallCheckDistance * facingDir, 0));
    }
    public void beginTimer()
    {
        stateTimer -= Time.deltaTime;
        
    }

    public virtual void EntityDeath()
    {

    }

}
