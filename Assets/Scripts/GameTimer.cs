using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameTimer : MonoBehaviour
{
    // Start is called before the first frame update
    //[SerializeField] private int _timeLimit = 60f;
    [SerializeField] private TMP_Text _timerLabel;
    [SerializeField] private GameFlowController _gameController;
    private float _timer;
    void Start()
    {
        
     }

    // Update is called once per frame
    void Update()
    {
        
    }
    void UpdateTimerLabel()
    {
        _timerLabel.text = "" + Mathf.FloorToInt(_timer);
    }
}
