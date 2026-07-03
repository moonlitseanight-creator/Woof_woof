using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class Ranch : MonoBehaviour
{
    [SerializeField] private GameObject ranchvfx;
    [SerializeField] private int hp;
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private float _speed = 2f;
    [SerializeField] private float _expired = 10f;
    private float _timer;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        if (collision.collider.TryGetComponent(out EriBullet bullet)) { hp--; }
        
            
        
    }
    void Update()
    {
        _timer += Time.deltaTime;
        
        if (hp == 0)
        {
            Instantiate(ranchvfx, transform.position, transform.rotation);
            ScoreController.Instance.AddScore(1);
            Destroy(gameObject);
            
        }
        else if (_timer >= _expired)
        {
            Destroy(gameObject);
            
        }

                //Destroy(gameObject);
    }
    public void Ranchfalling(Vector2 ranchfalling)
    {
        _rb.velocity = _speed * ranchfalling.normalized;

    }
     
    
}
