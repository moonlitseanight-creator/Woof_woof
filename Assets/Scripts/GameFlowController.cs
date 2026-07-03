using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFlowController : MonoBehaviour
{
    [SerializeField] private GameObject _gameOverScreen;
    [SerializeField] private GameObject _WinningScreen;
    private bool isPlaying = true;
    public bool IsPlayer => isPlaying;
    
    public void Joever()
    {
        if (isPlaying == false) return;
        _gameOverScreen.SetActive(true);
        Time.timeScale = 0f;
        isPlaying = false;
    }
    public void Timelineshift()
    {
        if (isPlaying == false) return;
        _WinningScreen.SetActive(true);
        Time.timeScale = 0f;
        isPlaying = false;
    }
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.R) && !isPlaying)
        {
            Restart();
        }
        if (Input.GetKeyDown(KeyCode.Q) && !isPlaying)
        {
            GetOUTTT();
        }
    }

    private void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    private void GetOUTTT()
    {
        SceneManager.LoadScene("MainMenu");
    }
    
}
