using System.Runtime.InteropServices;
using UnityEngine;

public class Entity_Combat : MonoBehaviour
{
    [SerializeField] Collider2D[] targets;
    [SerializeField] private float attackRadius;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private LayerMask whatIsTarget;
    [SerializeField]private float Damage;



    public Collider2D[] targetDetection()
    {
        
        return targets = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, whatIsTarget);

    }
    public void PerformAttack()
    {
        foreach (var target in targetDetection())
        {
            Entity_Health Health = target.GetComponent<Entity_Health>();
            if(Health != null)
            {
                Health.TakeDamage(Damage);
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }

}
