using UnityEngine;
using TMPro;

public class RecordManager : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI recordDisplay; // Arraste o 'RecordText' aqui

    [Header("Data References")]
    [SerializeField] private WeightCounter _weightCounter; // Arraste o objeto 'WeightCounterActual' aqui

    private float _highScoreWeight = 0f;

    void Start()
    {
        // Recupera o recorde salvo no dispositivo
        _highScoreWeight = PlayerPrefs.GetFloat("HighScoreWeight", 0f);
        UpdateRecordUI();
    }

    // Chamado pelo WinLose.cs quando o jogador colide ou perde vida
    public void CheckNewRecord()
    {
        // Calcula o peso total atual (Peso Base * Multiplicador)
        float currentWeight = _weightCounter.accumulatedWeight * _weightCounter.multiplier;

        if (currentWeight > _highScoreWeight)
        {
            _highScoreWeight = currentWeight;
            PlayerPrefs.SetFloat("HighScoreWeight", _highScoreWeight); // Salva o novo recorde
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
}