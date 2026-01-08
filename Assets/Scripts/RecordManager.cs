using UnityEngine;
using TMPro;

public class RecordManager : MonoBehaviour
{
    private const string HIGH_SCORE_KEY = "HighScoreWeight";

    [Header("UI References")]
    public TextMeshProUGUI recordDisplay;
    public TextMeshProUGUI currentScoreDisplay;

    [Header("Data References")]
    [SerializeField] private WeightCounter _weightCounter;

    private float _highScoreWeight = 0f;

    void Start()
    {
        _highScoreWeight = PlayerPrefs.GetFloat(HIGH_SCORE_KEY, 0f);
        UpdateRecordUI();
    }

    void Update()
    {
        UpdateCurrentScoreUI();
    }

    public void CheckNewRecord()
    {
        float currentWeight = _weightCounter.accumulatedWeight * _weightCounter.multiplier;

        if (currentWeight > _highScoreWeight)
        {
            _highScoreWeight = currentWeight;
            PlayerPrefs.SetFloat(HIGH_SCORE_KEY, _highScoreWeight);
            PlayerPrefs.Save();
            UpdateRecordUI();
            Debug.Log("Novo Recorde de Peso: " + _highScoreWeight);
        }
    }

    private void UpdateRecordUI()
    {
        if (recordDisplay != null)
        {
            recordDisplay.text = "RECORDE: " + _highScoreWeight.ToString("F1") + " KG";
        }
    }

    private void UpdateCurrentScoreUI()
    {
        if (currentScoreDisplay != null && _weightCounter != null)
        {
            float currentWeight = _weightCounter.accumulatedWeight * _weightCounter.multiplier;
            currentScoreDisplay.text = "PONTUAÇÃO: " + currentWeight.ToString("F1") + " KG";
        }
    }

    public float GetCurrentScore()
    {
        return _weightCounter.accumulatedWeight * _weightCounter.multiplier;
    }

    public float GetHighScore()
    {
        return _highScoreWeight;
    }
}