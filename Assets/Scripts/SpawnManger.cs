using UnityEngine;

public class SpawnManger : MonoBehaviour
{
    [SerializeField] private GameObject[] _animalArray;

    [SerializeField] private Transform _leftSpawnTop;
    [SerializeField] private Transform _leftSpawnBottom;

    [SerializeField] private Transform _rightSpawnTop;
    [SerializeField] private Transform _rightSpawnBottom;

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
        bool isVertical = Random.Range(0,2) == 1 ? true : false;
        if(isVertical)
        {
            _spawnPosition = _leftSpawnTop.position;
            _spawnPosition.x = Random.Range(_leftSpawnTop.position.x, _rightSpawnTop.position.x);
            Instantiate(_animalArray[Random.Range(0,_animalArray.Length)],
            _spawnPosition,
            _leftSpawnTop.rotation);
        }
        else
        {
            _spawnPosition = new Vector3
            {
                z = Random.Range(_leftSpawnTop.position.z, _rightSpawnBottom.position.z)
            };
            bool isLeft = Random.Range(0,2) == 1 ? true : false;
            if(isLeft)
            {
                Debug.Log("Spawn Left");
                _spawnPosition.x = _leftSpawnBottom.position.x;
                Instantiate(_animalArray[Random.Range(0,_animalArray.Length)],
                _spawnPosition,
                _leftSpawnBottom.rotation);
            }
            else
            {
                Debug.Log("Spawn Right");
                _spawnPosition.x = _rightSpawnBottom.position.x; 
                Instantiate(_animalArray[Random.Range(0,_animalArray.Length)],
                _spawnPosition,
                _rightSpawnBottom.rotation);
            }
           
        }

    }


}
