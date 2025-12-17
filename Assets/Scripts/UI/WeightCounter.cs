using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WeightCounter : MonoBehaviour
{

    [Header("Float Values")]
    public float weight = 0.0f;
    public float accumulatedWeight = 0.0f;
    public float multiplier;

    [Header("UI Counters")]
    public TMPro.TMP_Text currentWeight_ui;
    public TMPro.TMP_Text accumulatedWeight_ui;

    [Header("Max Charge Capacity")]
    public Slider sliderCharge;
    [SerializeField]
    private GameConfigSO _gameConfig;

    [SerializeField]
    private TextMeshProUGUI floatingText;

    private void Awake()
    {
        sliderCharge.value = 0;
        sliderCharge.maxValue = _gameConfig.maxCharge;
    }

    private void FixedUpdate() {
        ShowWeight();
    }

    private void ShowWeight()
    {
        float newWeight = weight * multiplier;
        string txtWeight = newWeight.ToString("F1");
        string[] txt = txtWeight.Split(',');

        if(txt.Length > 1)
        {
            currentWeight_ui.text = txt[0] + "<size=30>."+ txt[1] +"kg</size>";
        }
        else
        {
            currentWeight_ui.text = txt[0] + "<size=30>.0kg</size>";
        }
        accumulatedWeight_ui.text = (accumulatedWeight * multiplier).ToString("F1") + " KG";
    }

    public void AddWeight(float mass)
    {
        floatingText.gameObject.SetActive(true);
        sliderCharge.value += mass;
        floatingText.text = mass.ToString();

        StartCoroutine(FloatingTextPopup());
    }

    IEnumerator FloatingTextPopup()
    {
        yield return new WaitForSeconds(1f);
        floatingText.gameObject.SetActive(false);
        floatingText.text = accumulatedWeight.ToString();
    }

    public void TrashClean()
    {
        weight = 0;
        sliderCharge.value = 0;

        floatingText.gameObject.SetActive(true);
        StartCoroutine(FloatingTextPopup());
    }
}