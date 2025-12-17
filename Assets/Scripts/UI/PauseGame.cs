using UnityEngine;
using UnityEngine.UI;

public class PauseGame : MonoBehaviour
{
    public Sprite play_sprite;
    public Sprite pause_sprite;
    public Image btn_img;
    public GameObject pause_panel;
    private bool is_paused = false;

    private void Pause()
    {
        Time.timeScale = 0;
        pause_panel.SetActive(true);
        btn_img.sprite = play_sprite;
        is_paused = true;
    }

    private void Play()
    {
        Time.timeScale = 1;
        pause_panel.SetActive(false);
        btn_img.sprite = pause_sprite;
        is_paused = false;
    }
    
    public void SwitchPause()
    {
        if (is_paused)
        {
            Play();
        }
        else
        {
            Pause();
        }
    }
}
