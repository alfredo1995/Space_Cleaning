using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveStation : MonoBehaviour
{
    public float speed;
    public Transform spawnStation;

    public DropTrash dropTrash;

    private void Awake() {

    }

    private void Start() {
        //_rb.AddForce(Vector2.left * speed);
    }

    private void FixedUpdate() {
        //transform.Translate(Vector3.left * Time.deltaTime * speed);
    }

    private void Update() {
        transform.Translate(Vector3.left * Time.deltaTime * speed);
        ResetPosition();
    }
         
    private void ResetPosition()
    {
        if(transform.localPosition.x < -2750)
        {
            transform.position = spawnStation.position;
            dropTrash.Sprite.enabled = false;
        }
    }
}
