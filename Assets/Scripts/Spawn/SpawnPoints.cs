using UnityEngine;

public class SpawnPoints : MonoBehaviour
{
    
    [Header("Spawn points")]
    public Transform spawnRight;
    public Transform spawnLeft;
    public Transform spawnTopLeft;
    public Transform spawnTopRight;

    private Transform FindSpawn(string name)
    {
        return GameObject.Find(name).transform;
    }

    private void SetupSpawnPoints()
    {
        spawnRight = FindSpawn("SpawnRight");         
        spawnLeft = FindSpawn("SpawnLeft");         
        spawnTopLeft = FindSpawn("SpawnTopLeft");         
        spawnTopRight = FindSpawn("SpawnTopRight");      
    }

    private void Awake() {
        SetupSpawnPoints();
    }

}
