using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PeriodicSpawner : MonoBehaviour
{
    public GameObject _object;
    public float period;
    public bool _isActive = true;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(Spawn(period));
    }

    // Update is called once per frame

    IEnumerator Spawn(float time){
        while(_isActive)
        {
            Instantiate(_object, transform.position, transform.rotation, transform.parent); 
            yield return new WaitForSeconds(time);
        }
    }
}
