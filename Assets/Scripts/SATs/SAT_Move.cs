using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SAT_Move : MonoBehaviour
{
    private Rigidbody2D _rb;
    private SAT_Create _sat;

    [SerializeField]
    private GameConfigSO _gameConfig;

    private void Awake() {
        _rb = GetComponent<Rigidbody2D>();
    }
    
    private void Move()
    {
        _rb.AddForce(Vector2.left * _gameConfig.speed, ForceMode2D.Impulse);
    }

    private void Start() {
        Move();
    }
}
