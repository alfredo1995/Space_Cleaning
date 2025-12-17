using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SAT_Create : MonoBehaviour
{
    private Transform _spawnRight;

    [Header("Setup Spawn")]
    public GameObject[] SATs;

    [Header("Setup SATs")]
    public float screenLimit_Left;
    public bool createSAT = true;
    private float _time = 0;
    private float _random = 0;

    [SerializeField]
    private GameConfigSO _gameConfig;

    private void Awake() {
        _spawnRight = GameObject.Find("SpawnRight").transform;
        _random = Random.Range(1, _gameConfig.timeToSpawn);
    }

    private void CheckIfExist()
    {
        if(createSAT)
        {
            Create();
        }
    }

    private void Create()
    {
        _time += Time.deltaTime;
        if(_time >= _random)
        {
            Instantiate(SATs[Random.Range(0, SATs.Length)], _spawnRight.position, _spawnRight.rotation, _spawnRight.parent.parent);
            createSAT = false;
            _time = 0;
            _random = Random.Range(1, _gameConfig.timeToSpawn);
        }
    }

    private void FixedUpdate() {
        CheckIfExist();
    }

}
