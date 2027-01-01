using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TinyRoadTrip.Gameplay;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    // Start is called before the first frame update

    AudioManager audiomanager;
    public GameObject GameOverUI;

    private void Awake()
    {

        



    }
    void Start()
    {
        Time.timeScale = 1;
        AudioManager.instance.Play("CarRev");

        if(GameOverUI != null)
        {
           GameOverUI.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Obstacle")
        {
            
            AudioManager.instance.Play("PlayerCrash");
            AudioManager.instance.Stop("CarRev");

        }

    }

    // Raised once when the run ends (coins save, combo resets).
    public event System.Action GameOver;

    public void OnPlayerHitObstacle()
    {
        // Stops playing Audio
        Time.timeScale = 0;

        GameOver?.Invoke();

        if (MusicPlayer.Instance != null) MusicPlayer.Instance.StopMusic();
        AudioManager.instance.Stop("CarRev");
        AudioManager.instance.Play("GameOver");

        //GameOver UI
        if (GameOverUI!=null) 
        {
            GameOverUI.SetActive(true);
        }
                
    }

    public void RestartGame()
    {
        if (ObjectSpawner.spawnerInstance != null)
            ObjectSpawner.spawnerInstance.DisableAllObjects();
        Time.timeScale = 1;
        AudioManager.instance.Stop("GameOver");
        SceneManager.LoadScene(1);

    }

    public void Close()
    {
        Time.timeScale = 1;
        // AudioManager survives the scene change, so the driving sounds would play on under the menu music.
        AudioManager.instance.Stop("CarRev");
        AudioManager.instance.Stop("GameOver");
        SceneManager.LoadScene(0);
    }

}

