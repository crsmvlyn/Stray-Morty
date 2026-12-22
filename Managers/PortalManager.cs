using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalManager : MonoBehaviour
{
    private CurrencyManager currencyManager;
    [SerializeField] public Transform spawnPoint;
    [SerializeField] private int portalFluidGoal;
    [SerializeField] private GameObject canvas;
    [SerializeField] private GameObject portal;
    [SerializeField] private string level_Name;
    private bool isPortalOpened = false;
     

    private void Awake()
    {
        currencyManager = GetComponent<CurrencyManager>();
        
    }

    private bool CheckPortal() => currencyManager.portalFluid == portalFluidGoal;



    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Portal") && CheckPortal())
        {
            SceneManager.LoadScene(level_Name);
        }
    }
    public void ActivatePortal()
    {
        if (CheckPortal() && isPortalOpened == false)
        {
            Debug.Log("fluidler toplandı");
            SetPortalPosition();
            portal.SetActive(true);
            isPortalOpened = true;
        }
            
    }
    // Update is called once per frame
    void Update()
    {
        ActivatePortal();
    }

    public void SetPortalPosition()
    {
        portal.transform.position = spawnPoint.position;
    }
}
