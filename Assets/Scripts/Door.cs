using Assets.Globals;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{


    public int sceneToChangeTo;
    public GameObject Player;
    public bool isEnteringHouse;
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
            //if (isEnteringHouse)
            //{
            //    DontDestroyOnLoad(Player);
            //    Player.gameObject.SetActive(false);
            //}
            SceneManager.LoadScene(sceneToChangeTo);
        }
    }
}
