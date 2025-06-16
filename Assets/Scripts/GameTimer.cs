using UnityEngine;
using UnityEngine.UI;

public class GameTimer : MonoBehaviour
{
    private GameManager gameManager;
    public float time = 60f;  
    public bool onTime = true;  
    public Text timerText;  

    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    void Update()
    {
        if (onTime && time > 0)
        {
            time -= Time.deltaTime;
            UpdateTime();

        }
        else if (time <= 0 && onTime)
        {
            onTime = false;
            time = 0;
            UpdateTime();
            TimeEnd();
        }
    }

    void UpdateTime()
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    void TimeEnd()
    {
        gameManager.GameOver();
    }
}
