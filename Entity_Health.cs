using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class Entity_Health : MonoBehaviour
{

    protected Entity_VFX entityVfx;
    [SerializeField] public float health =100;
    [SerializeField] protected bool isDead;
    Enemy enemy;
    Entity entity;

    protected virtual void Awake()
    {
        entity = GetComponent<Entity>();
        entityVfx = GetComponent<Entity_VFX>();
    }

    public void ReduceHealth(float damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Die();

        }

    }
    public void TakeDamage(float damage)
    {
        if (isDead)
        {
            return;
        }
        entityVfx.PlayOnDamageVFX();
        ReduceHealth(damage);
    }

    public void Die()
    {
        isDead = true;
        entity?.EntityDeath();
    }
}
