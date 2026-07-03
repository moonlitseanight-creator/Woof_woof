using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyParticle : MonoBehaviour
{
    [SerializeField] ParticleSystem _particleSystem;
    
    private void Awake()
    {
        
        _particleSystem.Play();
        if(_particleSystem.isPlaying == false)
        {
            Destroy(gameObject);
        }
    }
    private void Update()
    {
        if (_particleSystem.isPlaying == false)
        {
            Destroy(gameObject);
        }
    }
}
