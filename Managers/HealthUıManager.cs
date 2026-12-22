using UnityEngine;

public class HealthUıManager : MonoBehaviour
{
    [SerializeField] private GameObject[] Healths;
    Entity_Health targetHealth;
    private float healthDiff;
    private void Awake()
    {
        targetHealth = GetComponentInParent<Entity_Health>();
    }

    private void DeleteMortyHead()
    {
        
        healthDiff = 4 - targetHealth.health;
        for(int i =0; i < healthDiff; i++)
        {
            Healths[i].SetActive(false);
        }
    }
    private void Update()
    {
        DeleteMortyHead();
    }


}
