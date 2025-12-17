using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    private Transform _player;
    public Vector3 offset;

    private void Awake() {
        _player = GameObject.Find("Player").transform;
    }

    private void Update() {
        transform.position = _player.position + offset;
    }

    private void FixedUpdate() {
        transform.position = _player.position + offset;
    }   

}
