using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;

public class CreateMainMenuButtons : EditorWindow
{
    [MenuItem("Tools/Create Main Menu Buttons")]
    public static void CreateButtonsMenuItem()
    {
        CreateButtons();
    }

    [InitializeOnLoadMethod]
    private static void OnProjectLoaded()
    {
        EditorApplication.delayCall += () =>
        {
            if (EditorSceneManager.GetActiveScene().name == "Scene.MainMenu")
            {
                GameObject canvas = GameObject.Find("Canvas");
                if (canvas != null && canvas.transform.Find("BtnPlay") == null)
                {
                    Debug.Log("🎨 Detectado menu vazio. Criando botões automaticamente...");
                    CreateButtons();
                }
            }
        };
    }

    public static void CreateButtons()
    {
        GameObject canvas = GameObject.Find("Canvas");
        if (canvas == null)
        {
            Debug.LogError("Canvas não encontrado na cena!");
            return;
        }

        GameObject gameStartManager = GameObject.Find("GameStartManager");
        if (gameStartManager == null)
        {
            Debug.LogError("GameStartManager não encontrado na cena!");
            return;
        }

        GameStartManager manager = gameStartManager.GetComponent<GameStartManager>();
        if (manager == null)
        {
            Debug.LogError("Componente GameStartManager não encontrado!");
            return;
        }

        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");

        // Criar Botão JOGAR
        GameObject btnPlay = CreateButton(canvas.transform, "BtnPlay", new Vector2(0, 100), 
            new Color(0.2f, 0.8f, 0.3f), new Color(0.3f, 1f, 0.4f), "JOGAR", font);
        AddButtonListener(btnPlay, manager, "StartGame");

        // Criar Botão RANKING
        GameObject btnLeaderboard = CreateButton(canvas.transform, "BtnLeaderboard", new Vector2(0, 0), 
            new Color(1f, 0.8f, 0.2f), new Color(1f, 0.9f, 0.4f), "RANKING", font);
        AddButtonListener(btnLeaderboard, manager, "ShowLeaderboard");

        // Criar Botão SAIR
        GameObject btnQuit = CreateButton(canvas.transform, "BtnQuit", new Vector2(0, -100), 
            new Color(0.9f, 0.2f, 0.2f), new Color(1f, 0.3f, 0.3f), "SAIR", font);
        AddButtonListener(btnQuit, manager, "QuitGame");

        Debug.Log("✅ Todos os botões do menu criados com sucesso!");
        EditorUtility.SetDirty(canvas);
    }

    private static GameObject CreateButton(Transform parent, string name, Vector2 position, 
        Color normalColor, Color highlightColor, string text, TMP_FontAsset font)
    {
        GameObject buttonObj = new GameObject(name, typeof(RectTransform));
        buttonObj.transform.SetParent(parent, false);

        RectTransform rectTransform = buttonObj.GetComponent<RectTransform>();
        rectTransform.anchoredPosition = position;
        rectTransform.sizeDelta = new Vector2(400, 80);

        Image image = buttonObj.AddComponent<Image>();
        image.color = normalColor;

        Button button = buttonObj.AddComponent<Button>();
        button.targetGraphic = image;
        
        ColorBlock colors = button.colors;
        colors.normalColor = normalColor;
        colors.highlightedColor = highlightColor;
        colors.pressedColor = new Color(normalColor.r * 0.5f, normalColor.g * 0.5f, normalColor.b * 0.5f);
        colors.selectedColor = normalColor;
        colors.fadeDuration = 0.1f;
        button.colors = colors;

        GameObject textObj = new GameObject("Text", typeof(RectTransform));
        textObj.transform.SetParent(buttonObj.transform, false);

        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        textRect.anchoredPosition = Vector2.zero;

        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.font = font;
        tmp.fontSize = 42;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;

        return buttonObj;
    }

    private static void AddButtonListener(GameObject buttonObj, GameStartManager manager, string methodName)
    {
        Button button = buttonObj.GetComponent<Button>();
        UnityAction action = null;

        if (methodName == "StartGame")
            action = new UnityAction(manager.StartGame);
        else if (methodName == "ShowLeaderboard")
            action = new UnityAction(manager.ShowLeaderboard);
        else if (methodName == "QuitGame")
            action = new UnityAction(manager.QuitGame);

        if (action != null)
            button.onClick.AddListener(action);
    }
}
