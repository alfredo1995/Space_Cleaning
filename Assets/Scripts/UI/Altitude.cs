using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Altitude : MonoBehaviour
{
    public TMPro.TMP_Text altitude_ui;
    private Transform player;
    public float minAltitude = -10f; // Defina o limite no Inspector

    private void Awake() {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void FixedUpdate() {
        altitude_ui.text = player.position.y.ToString("F0") + "KM";

        // Se cair demais, perde o jogo
        if (player.position.y < minAltitude)
        {
            WinLose.Instance.Lose();
        }
    }

}
