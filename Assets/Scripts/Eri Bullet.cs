using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EriBullet : MonoBehaviour
{
    [SerializeField] private GameObject impactvfx;
    [SerializeField] private float _speed = 2f;
    [SerializeField] private float _lifetime = 4f;
    private float _timer;
    private Rigidbody2D _rb;
    // Start is called before the first frame update
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }
    void Start()
    {
        
        
    }

    // Update is called once per frame
    void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= _lifetime)
        {
            Destroy(gameObject);
        }
        _rb.velocity = _speed * transform.up;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Instantiate(impactvfx, transform.position, transform.rotation);
        if (collision.collider.TryGetComponent(out Ranch ranch))
        {
            Destroy(gameObject);
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Saturday"))
        {
            Destroy(gameObject);
        }


        if (collision.collider.CompareTag("Ranch"))
        {
            Debug.Log("Kotome, that a ranch watch out!!!!");
        }
    }

}
