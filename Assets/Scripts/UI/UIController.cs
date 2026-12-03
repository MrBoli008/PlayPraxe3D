using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(UIDocument))]
public class UIController : MonoBehaviour
{
    [SerializeField] private string gameScene = "Game";
    [SerializeField] private string creditsScene = "Credits";

    private readonly List<(Button button, Action callback)> bindings = new();

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        Bind(root, "start-button", () => LoadScene(gameScene));
        Bind(root, "retry-button", () => LoadScene(gameScene));
        Bind(root, "credits-button", () => LoadScene(creditsScene));
        Bind(root, "quit-button", QuitGame);
    }

    void OnDisable()
    {
        foreach (var (button, callback) in bindings)
            button.clicked -= callback;

        bindings.Clear();
    }

    private void Bind(VisualElement root, string buttonName, Action callback)
    {
        var button = root.Q<Button>(buttonName);
        if (button == null) return;

        button.clicked += callback;
        bindings.Add((button, callback));
    }

    private void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}