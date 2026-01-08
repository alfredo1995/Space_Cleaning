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
        Debug.Log("[RecordManager] CheckNewRecord() iniciado");
        
        if (_weightCounter == null)
        {
            Debug.LogError("[RecordManager] _weightCounter é NULL!");
            return;
        }
        
        float currentWeight = _weightCounter.accumulatedWeight * _weightCounter.multiplier;
        Debug.Log($"[RecordManager] Peso atual: {currentWeight}, Recorde: {_highScoreWeight}");

        if (currentWeight > _highScoreWeight)
        {
            Debug.Log("[RecordManager] Novo recorde detectado!");
            _highScoreWeight = currentWeight;
            Debug.Log("[RecordManager] Salvando no PlayerPrefs...");
            PlayerPrefs.SetFloat(HIGH_SCORE_KEY, _highScoreWeight);
            PlayerPrefs.Save();
            Debug.Log("[RecordManager] PlayerPrefs salvo!");
            UpdateRecordUI();
            Debug.Log("Novo Recorde de Peso: " + _highScoreWeight);
        }
        
        Debug.Log("[RecordManager] CheckNewRecord() finalizado");
    }

    private void UpdateRecordUI()
    {
        Debug.Log("[RecordManager] UpdateRecordUI() iniciado");
        if (recordDisplay != null)
        {
            Debug.Log($"[RecordManager] Atualizando UI com recorde: {_highScoreWeight}");
            recordDisplay.text = "RECORDE: " + _highScoreWeight.ToString("F1") + " KG";
            Debug.Log("[RecordManager] UI atualizada com sucesso");
        }
        else
        {
            Debug.LogWarning("[RecordManager] recordDisplay é NULL!");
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