using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GetSpawnMode : MonoBehaviour
{
    private ResetPositionObj reset;
    private SpawnManager spawnManager;
    private void Awake() {
        spawnManager = GameObject.Find("SpawnManager").GetComponent<SpawnManager>();
        reset = GetComponent<ResetPositionObj>();
    }

    public void CheckSpawnMode()
    {
        gameObject.SetActive(false);
    }
}
