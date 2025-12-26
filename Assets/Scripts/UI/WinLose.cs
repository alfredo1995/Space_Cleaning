using UnityEngine;
using UnityEngine.SceneManagement;

public class WinLose : MonoBehaviour
{
    // Singleton para que outros scripts te encontrem fácil
    public static WinLose Instance;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    public void Win()
    {
        Debug.Log("Você venceu! Reiniciando fase...");
        Restart();
    }

    public void Lose()
    {
        // Procura o RecordManager e manda ele verificar o peso antes de dar o reset
        RecordManager record = Object.FindFirstObjectByType<RecordManager>();
        if (record != null)
        {
            record.CheckNewRecord();
        }

        Restart(); // Chama a função que você já tem para recarregar a cena
    }

    private void Restart()
    {
        // Pega o nome da cena que está aberta agora e recarrega
        string currentScene = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentScene);

        // Garante que o tempo volte ao normal caso o jogo estivesse pausado
        Time.timeScale = 1f;
    }
}