using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SocialPlatforms.Impl;
public class SatHealthCon : MonoBehaviour
{
    private static SatHealthCon _instance;
    public static SatHealthCon Instance => _instance;
    [SerializeField] private TMP_Text _healthlabel;
    private int _health;
    private void Awake()
    {
        _instance = this;

    }
    private void Start()
    {
        UpdateSatHealth();
    }
    void UpdateSatHealth()
    {
        _healthlabel.text = "Sat  " + _health;
    }
    public void AddScore(int amount)
    {
        _health += amount;
        UpdateSatHealth();
        
    }


















}
