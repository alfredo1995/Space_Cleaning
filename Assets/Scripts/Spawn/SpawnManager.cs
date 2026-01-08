using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class SpawnManager : MonoBehaviour
{
    
    [Header("Limit objects in screen")]
    public int limit_Instantiate;
    public int instances;

    [Header("Trash game objects")]
    public GameObject[] debris;

    [Header("Time to new random")]
    [SerializeField]
    private float timeToReset;
    private float _time = 0;

    [Header("Script Move reference")]
    public string direction;

    private Transform spawnRight;
    private Transform spawnLeft;
    private Transform spawnTopRight;
    private Transform spawnTopLeft;
    private SpawnPoints position;

    private void Awake() {
        SetupSpawnPoints();
        instances = 0;

        // para cada de bris cria uma piscina 

        foreach(GameObject debrisItem in debris)
        {
            ObjectPoolingForSpaceDebris.SharedInstance.CreatePool(debrisItem,  10);
        }

    }

    private void SetupSpawnPoints()
    {
        position = GetComponent<SpawnPoints>();
        spawnLeft = position.spawnLeft;
        spawnRight = position.spawnRight;
        spawnTopLeft = position.spawnTopLeft;
        spawnTopRight = position.spawnTopRight;
    }


    private float GetRandomValue()
    {
        return Mathf.Round(Random.Range(0f, 100.1f) * 1f)/1f;
    }

    private int SelectDebris()
    {
        int debrisSelected = Random.Range(0, debris.Length);
        return debrisSelected;
    }

    public void InstantiateDebris(Transform spawnPoint, int index)
    {
        Debug.Log($"[SpawnManager] InstantiateDebris chamado. SpawnPoint: {spawnPoint.name}, Index: {index}");
        
        if (index < 0 || index >= debris.Length)
        {
            Debug.LogError($"[SpawnManager] Index {index} está fora dos limites! debris.Length: {debris.Length}");
            return;
        }
        
        Debug.Log($"[SpawnManager] Buscando debris: {debris[index].gameObject.name}");
        GameObject trash = ObjectPoolingForSpaceDebris.SharedInstance.GetItemFromPool(debris[index].gameObject.name);

        if (trash != null)
        {
            Debug.Log($"[SpawnManager] Debris obtido do pool: {trash.name}");
            trash.transform.position = spawnPoint.position;
            trash.transform.rotation = spawnPoint.rotation;
            trash.SetActive(true);
            Debug.Log($"[SpawnManager] Debris ativado na posição: {spawnPoint.position}");
        }
        else
        {
            Debug.LogError("[SpawnManager] GetItemFromPool retornou NULL!");
        }
    }

    private void SelectSpawnPointAndCreate(int randomNumber)
    {
        switch (GetRandomValue())
        {
            case float n when n <= 80:
                //SpawnRight
                //Debug.Log("Spawn Right");
                direction = "rightToLeft";
                InstantiateDebris(spawnRight, randomNumber);
                instances++;
                break;

            case float n when n >= 81 && n <= 90:
                //SpawnLeft
                //Debug.Log("Spawn Left");
                direction = "leftToRight";
                InstantiateDebris(spawnLeft, randomNumber);
                instances++;
                break;

            case float n when n >= 91 && n <= 95:
                //SpawnTop
                //Debug.Log("Spawn Top A");
                direction = "topLeft";
                InstantiateDebris(spawnTopLeft, randomNumber);
                instances++;
                break;

            case float n when n >= 96:
                //SpawnTop
                //Debug.Log("Spawn Top B");
                direction = "topRight";
                InstantiateDebris(spawnTopRight, randomNumber);
                instances++;
                break;

            default:
                break;
        }
    }

    private void WaitToSpawn()
    {
        _time += Time.fixedDeltaTime;
        if(_time >= timeToReset)
        {
            SelectSpawnPointAndCreate(SelectDebris());  
            _time = 0;
        }
    }

    private void SetupScript()
    {
        SetupSpawnMethod();
    }

    private void SetupSpawnMethod()
    {
       WaitToSpawn();
    }

    private void FixedUpdate() 
    {
        SetupScript();
    }
}
