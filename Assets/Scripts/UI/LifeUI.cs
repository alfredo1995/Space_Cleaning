using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class LifeUI : MonoBehaviour
{

    [Header("Life value")]
    public Slider sliderLife;

    [SerializeField]
    private GameConfigSO _terraConfig;

    private void Awake() {
        sliderLife.minValue = 0;
        sliderLife.maxValue = _terraConfig.life;
        sliderLife.value = _terraConfig.life;
    }

    public void LoseLife(float value)
    {
        Debug.Log($"[LifeUI] LoseLife chamado. Valor: {value}, Vida atual: {sliderLife.value}");
        sliderLife.value -= value;
        Debug.Log($"[LifeUI] Nova vida: {sliderLife.value}");

        if (sliderLife.value <= 0)
        {
            Debug.Log("[LifeUI] Vida zerou! Chamando Lose()");
            if (WinLose.Instance != null)
            {
                Debug.Log("[LifeUI] WinLose.Instance encontrado, chamando Lose()");
                WinLose.Instance.Lose();
                Debug.Log("[LifeUI] Lose() executado");
            }
            else
            {
                Debug.LogError("[LifeUI] WinLose.Instance é NULL!");
            }
        }
    }
}
