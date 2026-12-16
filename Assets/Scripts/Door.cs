using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{


    public int sceneToChangeTo;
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

        Debug.Log("Changing Scene!");
        if (collision.gameObject.GetComponent<PlayerController>())
        {
            Debug.Log("Player Detected");
            SceneManager.LoadScene(sceneToChangeTo);
        }
    }
}
