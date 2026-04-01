using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class GameControllerScript : MonoBehaviour
{
    public GameObject gameOverPanel;
    public GameObject tapToStartGame;
    public GameObject scoreText;

    private void Start()
    {
        PaiseGame();
        gameOverPanel.SetActive(false);
        tapToStartGame.SetActive(true);
        scoreText.SetActive(false);
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Mouse0))
        {
            StartGame();
            tapToStartGame.SetActive(false);
        }
    }

    private void StartGame()
    {
        Time.timeScale = 1.0f;
        scoreText.SetActive(true);
    }

    public void PaiseGame()
    {
        Time.timeScale = 0.0f;
    }
    public void GameOver()
    {
        gameOverPanel.SetActive(true);
        scoreText.SetActive(false);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("Scene 1");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
