using UnityEngine;

public class TrapManager : MonoBehaviour
{
    [SerializeField] private float trapDamage = 1f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("DeadZone")) return;

        Entity_Health targetHealth = GetComponentInParent<Entity_Health>();
        if (targetHealth == null)
            targetHealth = other.GetComponent<Entity_Health>();

        targetHealth?.TakeDamage(trapDamage);
    }
}