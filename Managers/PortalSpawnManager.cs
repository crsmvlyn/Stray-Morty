using UnityEngine;

public class PortalSpawnManager : MonoBehaviour
{
   
    [SerializeField] public Transform portalPoint;
    [SerializeField] private GameObject portal;

    
    private void SpawnPortal()
    {
        portal.transform.position = portalPoint.position;
        
    }

    private void Update()
    {
        SpawnPortal();
    }
}
