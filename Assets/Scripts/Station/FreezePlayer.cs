using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FreezePlayer : MonoBehaviour
{
    public float speed;
    private void OnTriggerStay2D(Collider2D other) {
        if(other.gameObject.tag == "Player")
        {
            // Debug.Log("detect");
            Vector3 posTarget = new Vector3(other.transform.position.x, transform.position.y, other.transform.position.z);
            other.transform.position = Vector3.Lerp(other.transform.position, posTarget, Time.fixedDeltaTime * speed);
        }
    }
}
