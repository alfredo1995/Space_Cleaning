using UnityEngine;

[CreateAssetMenu(fileName = "GameConfigSO", menuName = "ScriptableObjects/Minigame/Config", order = 1)]
public class GameConfigSO : ScriptableObject
{
    [Header("Player Variables")]

    [Tooltip("Quantidade de vida da princesa Terra")]
    public float life = 100;

    [Tooltip("Quantidade de vida a ser reduzida ao colidir com um lixo")]
    public float loseLifePercent = 30;

    [Tooltip("Define a força de impulso do hover")]
    public float hoverForce = 0;

    [Tooltip("Capacidade máxima de carga de lixo")]
    public float maxCharge = 1.5f;

    [Header("SATs Variables")]
    [Space (30)]
    [Tooltip("Tempo, em segundos, entre criação de satélites")]
    public float timeToSpawn = 5;

    [Tooltip("Velocidade de movimentação dos satélites")]
    public float speed = 1;

    [Tooltip("Quantidade de lixo gerado por satélite destruído")]	
    public int amountDebris = 5;

    [Tooltip("Tempo de exibição do ícone de falha no GPS")]	
    public int gpsShowTime = 5;


    private void OnValidate() {
        if (hoverForce < 1)
        {
            hoverForce = 1;
            Debug.LogError("Hover Force não pode ser menor que 1");
        }

        if (life < 1)
        {
            life = 1;
            Debug.LogError("Life não pode ser menor que 1");
        }

        if (loseLifePercent < 1)
        {
            loseLifePercent = 1;
            Debug.LogError("Lose Life Percent não pode ser menor que 1");
        }

        if (maxCharge < 1)
        {
            maxCharge = 1;
            Debug.LogError("Max Charge não pode ser menor que 1");
        }

        if (timeToSpawn < 1)
        {
            timeToSpawn = 1;
            Debug.LogError("Time To Spawn não pode ser menor que 1");
        }

        if (speed < 1)
        {
            speed = 1;
            Debug.LogError("Speed não pode ser menor que 1");
        }

        if (amountDebris < 1)
        {
            amountDebris = 1;
            Debug.LogError("Amount Debris não pode ser menor que 1");
        }

    }
}