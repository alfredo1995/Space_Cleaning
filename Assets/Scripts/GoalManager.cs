// Crie um script chamado GoalManager.cs
using UnityEngine;

public class GoalManager : MonoBehaviour
{
    public float weightToWin = 100f; // Meta de 100kg
    private WeightCounter _weightCounter;

    void Start()
    {
        _weightCounter = FindObjectOfType<WeightCounter>();
    }

    void Update()
    {
        // Verifica se o peso acumulado atingiu a meta
        if (_weightCounter.accumulatedWeight >= weightToWin)
        {
            WinLose.Instance.Win();
        }
    }
}