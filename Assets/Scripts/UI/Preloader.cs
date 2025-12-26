using UnityEngine;

public class Preloader : MonoBehaviour
{
    public GameObject[] Telas;
    public GameObject btn_left;
    public GameObject btn_right;

    public int screen;

    private void Awake()
    {
        Time.timeScale = 0; // O jogo começa pausado
        screen = 1;
    }

    public void Next()
    {
        if (screen < Telas.Length)
        {
            screen++;
        }
        else
        {
            // Se estiver na última tela e apertar Next, o jogo começa
            Play();
        }
    }

    public void Previous()
    {
        if (screen > 1)
        {
            screen--;
        }
    }

    // Otimização: Chame isso apenas quando mudar de tela, não todo frame no Update
    private void ShowButtons()
    {
        btn_left.SetActive(screen > 1);

        // Se for a última tela, o botão 'Next' pode virar um 'Play' visualmente no Unity
        btn_right.SetActive(true);
    }

    private void ShowScreen()
    {
        for (int i = 0; i < Telas.Length; i++)
        {
            Telas[i].SetActive((i + 1) == screen);
        }
    }

    private void Update()
    {
        ShowScreen();
        ShowButtons();
    }

    public void Play()
    {
        Time.timeScale = 1; // DESTRAVA o jogo (física, timers, spawns voltam a rodar)
        this.gameObject.SetActive(false); // Esconde o painel de tutorial
    }
}