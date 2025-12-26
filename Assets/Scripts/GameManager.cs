using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Settings")]
    public float targetWeight = 100f;

    [Header("References")]
    // Arraste os objetos diretamente no Inspector para evitar buscas lentas
    [SerializeField] private WeightCounter _weightCounter;
    [SerializeField] private WinLose _winLose;

    private bool _gameEnded = false;

    void Update()
    {
        // Verifica se as referências existem e se o jogo já não acabou
        if (_weightCounter != null && _winLose != null && !_gameEnded)
        {
            // Verificamos o peso multiplicado (o que aparece na UI)
            float currentProgress = _weightCounter.accumulatedWeight * _weightCounter.multiplier;

            if (currentProgress >= targetWeight)
            {
                _gameEnded = true; // Impede que Win() seja chamado mil vezes por segundo
                _winLose.Win();
            }
        }
    }
}