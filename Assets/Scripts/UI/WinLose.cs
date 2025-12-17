using UnityEngine;
using UnityEngine.SceneManagement;

public class WinLose : MonoBehaviour
{
    public void Win()
    {
        SceneManager.LoadScene("StarGaze");
    }

    public void Lose()
    {
        SceneManager.LoadScene("DebrisDragonScene");
    }
}
