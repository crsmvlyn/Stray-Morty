using Unity.VisualScripting;
using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public int portalFluid = 0;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            portalFluid++;
            Debug.Log($"Toplanan portal fluid: {portalFluid}");

            AudioSource audioSource = other.GetComponent<AudioSource>();
            if (audioSource != null && audioSource.clip != null)
            {
                AudioSource.PlayClipAtPoint(audioSource.clip, other.transform.position, 2f);
            }

            Destroy(other.gameObject);
        }
        
    }


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
