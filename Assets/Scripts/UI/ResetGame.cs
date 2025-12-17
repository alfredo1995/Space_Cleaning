using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ResetGame : MonoBehaviour
{
    //LoadSceneMode.Additive, que especifica que a cena deve ser carregada de forma aditiva.
    //Isso significa que a cena será adicionada ao jogo atual, ao invés de substituir a cena atual.

    //LoadSceneMode.Single para  remove todas as cenas e carregar uma nova.
    // UnloadSceneAsync para não usar a cena anterior ao carregar uma nova.

    bool m_SceneLoaded;
    public Button m_LoadSceneButton, m_SetActiveButton;

    public void Awake()
    {
        // Envia o Scene ativo atual para o console
        Debug.Log("Active Scene : " + SceneManager.GetActiveScene().name);

        // Verifique se este botão existe
        if (m_LoadSceneButton != null)
        {
            // Busque o botão no inspetor. Certifique-se de definir isso na janela Inspetor
            Button loadButton = m_LoadSceneButton.GetComponent<Button>();

            // Chame a função LoadScene2Button() quando este botão é clicado
            loadButton.onClick.AddListener(LoadSceneButton);
        }

        if (m_SetActiveButton != null)
        {
            Button buttonTwo = m_SetActiveButton.GetComponent<Button>();
            buttonTwo.onClick.AddListener(SetActiveSceneButton);
        }
    }

    // Carregue a cena quando este botão for pressionado
    public void LoadSceneButton()
    {
        var currentScene = SceneManager.GetActiveScene();
        var index = currentScene.buildIndex;

        SceneManager.UnloadSceneAsync(currentScene);

        // Verifique se a segunda Cena ainda não foi adicionada
        if (m_SceneLoaded == false)
        {
            // Carrega a segunda cena
            SceneManager.LoadScene(index, LoadSceneMode.Additive);

            // Gera o nome do Scene ativo atual.
            // Observe que ele ainda produz o nome da primeira cena
            Debug.Log("Active Scene : " + SceneManager.GetActiveScene().name);

            // A cena foi carregada, saia deste método
            m_SceneLoaded = true;
        }
    }

    // Altere a Cena recém-carregada para ser a Cena ativa se ela estiver carregada
    public void SetActiveSceneButton()
    {
        // Permita que este outro botão seja pressionado quando o outro botão tiver sido pressionado (a cena 2 estiver carregada)
        if (m_SceneLoaded == true)
        {
            // Definir a Cena2 como a Cena ativa
            SceneManager.SetActiveScene(SceneManager.GetSceneByName("SceneNext"));

            // Ouput o nome da cena ativa
            // Veja agora que o nome está atualizado
            Debug.Log("Active Scene : " + SceneManager.GetActiveScene().name);
        }
    }

    /*
    public void ChangeSceneSingle(string sceneName)
    {
        SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
    }





    public void ReloadAdditiveScene(string sceneName)
        {
            SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);
        }


    public static void ReloadScene()
    {
        var currentScene = SceneManager.GetActiveScene();
        var index = currentScene.buildIndex;

        SceneManager.UnloadScene(currentScene);

        SceneManager.LoadScene("Index", LoadSceneMode.Additive);
    }


    public void ReloadAdditiveScene()
    {
        var currentScene = SceneManager.GetActiveScene();
        var index = currentScene.buildIndex;

        SceneManager.UnloadScene(currentScene);

        SceneManager.LoadScene(index, LoadSceneMode.Additive);
    }

    public static void LoadScene(string name)
    {
        var currentScene = SceneManager.GetActiveScene();

        SceneManager.UnloadScene(currentScene);

        SceneManager.LoadScene(name, LoadSceneMode.Additive);
    }
    
    */
}
