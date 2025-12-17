using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SAT_Defragment : MonoBehaviour
{
    private SpawnManager _spawnManager;
    private float _screenLimit_Left;
    private SAT_Create _sat;
    private FailComm _failComm;

    [SerializeField]
    private GameConfigSO _gameConfig;

    private void Awake() {
        _spawnManager = GameObject.Find("SpawnManager").GetComponent<SpawnManager>();
        _sat = GameObject.Find("SpawnManager").GetComponent<SAT_Create>();
        _failComm = GameObject.Find("Comm_HIT").GetComponent<FailComm>();
    }

    private void Start() {
        _screenLimit_Left = _sat.screenLimit_Left;
    }

    public void CreateSmallDebris()
    {
        for (int i = 0; i < _gameConfig.amountDebris; i++)
        {
            int random = Random.Range(0,8);
            _spawnManager.InstantiateDebris(transform, random);
        }
        DestroySAT();
        _failComm.StartCoroutine(_failComm.FailHover());
    }

    private void DestroySAT()
    {
        Destroy(gameObject);
        _sat.createSAT = true;
    }

    private void Update() {
        if(transform.localPosition.x < _screenLimit_Left) { DestroySAT(); }
    }
}
