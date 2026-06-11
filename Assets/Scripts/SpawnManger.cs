using UnityEngine;

public class SpawnManger : MonoBehaviour
{
    [SerializeField] private GameObject[] _animalArray;

    [SerializeField] private Transform _leftSpawn;

    [SerializeField] private Transform _rightSpawn;

    [SerializeField] private float _spawnInterval;
    [SerializeField] private float _burstSpawnInterval;
    [SerializeField] private int _numberOfSpawnWhenBurst;
    private float _spawnTimer;
    private float _burstSpawnTimer;
    private Vector3 _spawnPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        _spawnTimer += Time.deltaTime;
        _burstSpawnTimer += Time.deltaTime;
        HandleSpawn();
        HandleBurstSpawn();
    }

    private void HandleSpawn()
    {
        if(_spawnTimer > _spawnInterval)
        {
           Spawn();
           _spawnTimer = 0;
        }
    }

    private void HandleBurstSpawn()
    {
        if(_burstSpawnTimer > _burstSpawnInterval)
        {
            for(int i = 0; i < _numberOfSpawnWhenBurst - 1; i++)
            {
                Spawn();
            }
            _burstSpawnTimer = 0;
        }
  
    }

    private void Spawn()
    {
        Vector3 randomPosition = _leftSpawn.position;
        randomPosition.x = Random.Range(_leftSpawn.position.x, _rightSpawn.position.x);
        Instantiate(_animalArray[Random.Range(0,_animalArray.Length)]
        , randomPosition
        , _leftSpawn.rotation);
    }


}
