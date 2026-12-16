using UnityEngine;
using UnityEngine.SceneManagement;

public class SpawnTrigger : MonoBehaviour
{

    public GameObject spawnner;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        
        if (collision.gameObject.GetComponent<PlayerController>())
        {

            Debug.Log("Player Detected");
            spawnner.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<PlayerController>())
        {

            Debug.Log("Player Detected");
            spawnner.gameObject.SetActive(false);
        }
    }
}
