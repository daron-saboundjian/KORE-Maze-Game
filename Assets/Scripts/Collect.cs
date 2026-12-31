using UnityEngine;

public class PickUp : MonoBehaviour
{
    public GameManager gameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Item picked up!");
            gameManager.currentGems += 1;
            gameManager.UpdateGemUI();
            Destroy(gameObject);
            
        }
    }
}
