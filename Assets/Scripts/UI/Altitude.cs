using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Altitude : MonoBehaviour
{
    public TMPro.TMP_Text altitude_ui;
    private Transform player;

    private void Awake() {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void FixedUpdate() {
        altitude_ui.text = player.position.y.ToString()+"KM";
    }

}
