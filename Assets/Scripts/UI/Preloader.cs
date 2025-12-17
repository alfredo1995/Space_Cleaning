using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Preloader : MonoBehaviour
{
    public GameObject[] Telas;
    public GameObject btn_left;
    public GameObject btn_right;

    public int screen;

    private void Awake() {
        Time.timeScale = 0;
        screen = 1;
    }

    public void Next() {
        if(screen < Telas.Length) {
            screen++;
        }
    }

    public void Previous () {
        if(screen > 1) {
            screen--;
        }
    }

    private void ShowButtons()
    {
        if(screen == 1) {
            btn_left.SetActive(false);
            btn_right.SetActive(true);
        } else if(screen == Telas.Length) {
            btn_left.SetActive(true);
            btn_right.SetActive(false);
        } else {
            btn_left.SetActive(true);
            btn_right.SetActive(true);
        }
    }

    private void ShowScreen() {
        switch (screen)
        {
            case 1:
                Telas[0].SetActive(true);
                Telas[1].SetActive(false);
                Telas[2].SetActive(false);
                break;
            case 2:
                Telas[0].SetActive(false);
                Telas[1].SetActive(true);
                Telas[2].SetActive(false);
                break;
            case 3:
                Telas[0].SetActive(false);
                Telas[1].SetActive(false);
                Telas[2].SetActive(true);
                break;
            default:
                break;
        }
    }

    private void Update() {
        ShowScreen();
        ShowButtons();
    }

    public void Play() {
        Time.timeScale = 1;
        this.gameObject.SetActive(false);
    }
}
