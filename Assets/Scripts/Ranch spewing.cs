using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ranchspewing : MonoBehaviour
{
    
    [SerializeField] private int hp;
    [SerializeField] private Ranch _meteorPrefab;
    [SerializeField] private float _spawnHeight = 6f;
    [SerializeField] private float _spawnHorizontalRange = 8f;
    [SerializeField] private float _speedRanch = 2f;
    [SerializeField] private GameObject _player;
    [SerializeField] private float _ranchtime = 10f;
    [SerializeField] private GameFlowController _gameFlowController;
    private float _spawnTimer;
    void Start()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.collider.TryGetComponent(out EriBullet bullet)) 
        { hp--; }
        { SatHealthCon.Instance.AddScore(1); }


    }

    // Update is called once per frame
    void Update()
    {
        _spawnTimer += Time.deltaTime;
        if (hp == 0)
        {
            ScoreController.Instance.AddScore(1);
            Destroy(gameObject);
            _gameFlowController.Joever();
        }
        else if (_spawnTimer >= _ranchtime)
        {
            
            
            SpawnRanch();
            SpawnRanch();
            SpawnRanch();
            _spawnTimer = 0f;   
        } 
        //if (Input.GetKeyDown(KeyCode.Space))
        //{
        //    Debug.Log("The Saturday behavior");
        //    SpawnRanch();
        //}
    }
    void SpawnRanch()
    {
        Ranch spawnedRanch = Instantiate(_meteorPrefab, GetRandomSpawnPosition(), Quaternion.identity);
        spawnedRanch.Ranchfalling(_player.transform.position - spawnedRanch.transform.position);
    }
    Vector3 GetRandomSpawnPosition()
    {
        return new Vector3(
            Random.Range(-_spawnHorizontalRange, _spawnHorizontalRange), _spawnHeight, 0f);
    }
    
}

