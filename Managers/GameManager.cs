using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject GameOverPanel;
    [SerializeField] private GameObject morty;
    private Entity_Health mortyhealth;
    
    private void Awake()
    {
       mortyhealth = morty.GetComponent<Entity_Health>();
    }
    private void GameOver()
    {
        if(mortyhealth.health <= 0)
        {
            GameOverPanel.SetActive(true);
            Destroy(morty);
        }
    }
    private void Update()
    {
        GameOver();
    }
    public void LoadMainLevel()
    {
        SceneManager.LoadScene("Main");
    }
    public void ExitGame()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
