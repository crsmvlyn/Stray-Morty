using UnityEngine;
using UnityEngine.SceneManagement;

public class DeadZone : MonoBehaviour
{
    
    [SerializeField] private GameObject GameOverPanel;
    [SerializeField] private Collider2D mortyCollier2D;
    [SerializeField] private GameObject morty;

    private void Awake()
    {
        mortyCollier2D = GetComponent<Collider2D>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.CompareTag("sıfır"))
        {
            GameOverPanel.SetActive(true);
            Destroy(morty);
        }
    }
}
