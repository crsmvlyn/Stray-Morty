using UnityEngine;

public class EntityAnimationEvents : MonoBehaviour
{
    [SerializeField] private Entity entity;
    private Entity_Combat combat;

    private void Awake()
    {
        entity = GetComponentInParent<Entity>();
        combat = GetComponentInParent<Entity_Combat>();
    }
    
    private void CurrentStateTrigger()
    {
        entity.CallTrigger();
    }

    public void AttackTrigger()
    {
        combat.PerformAttack();
    }

}
