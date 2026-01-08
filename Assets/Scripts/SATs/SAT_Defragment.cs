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
        GameObject spawnManagerObj = GameObject.Find("SpawnManager");
        if (spawnManagerObj != null)
        {
            _spawnManager = spawnManagerObj.GetComponent<SpawnManager>();
            _sat = spawnManagerObj.GetComponent<SAT_Create>();
        }
        
        GameObject commHitObj = GameObject.Find("Comm_HIT");
        if (commHitObj != null)
        {
            _failComm = commHitObj.GetComponent<FailComm>();
        }
    }

    private void Start() {
        if (_sat != null)
        {
            _screenLimit_Left = _sat.screenLimit_Left;
        }
    }

    public void CreateSmallDebris()
    {
        Debug.Log("[SAT_Defragment] CreateSmallDebris iniciado");
        
        if (_spawnManager != null)
        {
            Debug.Log($"[SAT_Defragment] Criando {_gameConfig.amountDebris} debris");
            for (int i = 0; i < _gameConfig.amountDebris; i++)
            {
                int random = Random.Range(0,8);
                Debug.Log($"[SAT_Defragment] Criando debris {i+1}/{_gameConfig.amountDebris}, random: {random}");
                _spawnManager.InstantiateDebris(transform, random);
            }
            Debug.Log("[SAT_Defragment] Todos debris criados");
        }
        else
        {
            Debug.LogWarning("[SAT_Defragment] _spawnManager é NULL!");
        }
        
        Debug.Log("[SAT_Defragment] Iniciando FailHover");
        if (_failComm != null)
        {
            _failComm.StartCoroutine(_failComm.FailHover());
            Debug.Log("[SAT_Defragment] FailHover iniciado");
        }
        else
        {
            Debug.LogWarning("[SAT_Defragment] _failComm é NULL!");
        }
        
        Debug.Log("[SAT_Defragment] Chamando DestroySAT");
        DestroySAT();
    }

    private void DestroySAT()
    {
        Debug.Log("[SAT_Defragment] DestroySAT iniciado");
        if (_sat != null)
        {
            Debug.Log("[SAT_Defragment] Definindo createSAT = true");
            _sat.createSAT = true;
        }
        else
        {
            Debug.LogWarning("[SAT_Defragment] _sat é NULL!");
        }
        Debug.Log("[SAT_Defragment] Destruindo gameObject");
        Destroy(gameObject);
        Debug.Log("[SAT_Defragment] GameObject destruído");
    }

    private void Update() {
        if (_sat != null && transform.localPosition.x < _screenLimit_Left) 
        { 
            DestroySAT(); 
        }
    }
}
