using UnityEngine;

public class TestGameOver : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            Debug.Log("Testando Game Over...");
            if (WinLose.Instance != null)
            {
                WinLose.Instance.GameOver();
            }
            else
            {
                Debug.LogError("WinLose.Instance é NULL!");
            }
        }
    }
}
