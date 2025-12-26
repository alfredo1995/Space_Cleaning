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
        sliderLife.value -= value;

        if (sliderLife.value <= 0)
        {
            // Chama a instância global do WinLose que criamos acima
            if (WinLose.Instance != null)
            {
                WinLose.Instance.Lose();
            }
        }
    }
}
