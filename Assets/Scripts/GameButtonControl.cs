using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameButtonControl : MonoBehaviour
{
    public void Restart()
    {
        SceneManager.LoadScene("GameplayScene");

    }


    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
