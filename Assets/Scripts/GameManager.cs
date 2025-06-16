using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject startContainer;
    public GameObject heartContainer;
    public GameObject timer;
    public GameObject player;
    public GameObject grid;
    private SpawnManager spawnManager;
    public AudioSource music; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnManager = GameObject.Find("SpawnManager").GetComponent<SpawnManager>();
        ShowMenu();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowMenu()
    {
        music.Play();
        startContainer.SetActive(true);
        heartContainer.SetActive(false);
        timer.SetActive(false);
        player.SetActive(false);
        grid.SetActive(false);
        spawnManager.gameObject.SetActive(false);
        Time.timeScale = 0;
    }

    public void StartGame(int difficulty)
    {
        startContainer.SetActive(false);
        heartContainer.SetActive(true);
        timer.SetActive(true);
        player.SetActive(true);
        grid.SetActive(true);
        spawnManager.gameObject.SetActive(true);
        spawnManager.InvokeEnemy(difficulty);
        Time.timeScale = 1;
    }

    public void GameOver()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);;
    }
}
