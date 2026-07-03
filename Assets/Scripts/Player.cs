using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class Player : MonoBehaviour
{
    [SerializeField] private int hp;
    [SerializeField] private float _speed;
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private EriBullet _laser;
    [SerializeField] private Vector2 _posLimit;
    [SerializeField] private GameFlowController _gameFlowController;
    [SerializeField] private Flashbang _flashbang;

    
    // Start is called before the first frame update
    void Start()
    {
        //Debug.Log("WOOF WOOF WOOF");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.TryGetComponent(out Ranch ranched)) { hp--;
            _flashbang.RanchAction();}

    }
    // Update is called once per frame
    void Update()
    {
        CalculateMovement();
        CheckFireLaser();
        if (hp == 0)
        {
            Debug.Log("The Ranch Incident");
            _gameFlowController.Joever();
        }
        //Vector2 movement = new Vector2(xInput, yInput) .normalized * _speed * Time.deltaTime;

        //transform.position += (Vector3)movement;

        //Vector3 pos = transform.position;
        //pos.y += _speed * Time.deltaTime;
        //transform.position = pos;
        //Debug.Log("muhahahah");
    }

    private void CalculateMovement()
    {
        float xInput = Input.GetAxis("Horizontal");
        float yInput = Input.GetAxis("Vertical");

        _rb.velocity = (new Vector3(xInput, yInput).normalized) * _speed;
        transform.position = new Vector3(Mathf.Clamp(transform.position.x, -_posLimit.x, _posLimit.x), Mathf.Clamp(transform.position.y, -_posLimit.y, _posLimit.y));
    }
    private void CheckFireLaser()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            Instantiate(_laser, transform.position, transform.rotation);
            
        }
        
    }

    
    
}
