using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SocialPlatforms.Impl;
public class ScoreController : MonoBehaviour
{
    private static ScoreController _instance;
    public static ScoreController Instance => _instance;
    [SerializeField] private TMP_Text _scorelabel;

    private int _score;
    private void Awake()
    {
        _instance = this;
        
    }
    private void Start()
    {
        UpdateScoreLab();
    }
    void UpdateScoreLab()
    {
        _scorelabel.text = "Score " + _score; 
    }
    public void AddScore(int amount)
    {
        _score += amount;
        UpdateScoreLab();
        Debug.Log(_score);
    }


}
