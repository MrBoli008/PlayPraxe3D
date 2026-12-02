using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public enum GameState { Playing, Won, Lost }

    public static GameManager Instance { get; private set; }
    public static bool IsOver => Instance != null && Instance.State != GameState.Playing;

    public int targetDeliveries = 5;
    public float timeLimit = 0f;
    public KeyCode restartKey = KeyCode.R;
    public bool showHud = true;

    public GameState State { get; private set; } = GameState.Playing;
    public int Delivered { get; private set; }
    public float TimeLeft { get; private set; }

    public event Action<int, int> DeliveryChanged;
    public event Action<GameState> StateChanged;

    private PlayerHealth player;
    private PlayerController playerController;
    private GUIStyle labelStyle;
    private GUIStyle bigStyle;
    private GUIStyle hintStyle;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Bootstrap()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        EnsureExists();
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        EnsureExists();
    }

    static void EnsureExists()
    {
        if (Instance == null && PlayerHealth.Instance != null)
            new GameObject("GameManager").AddComponent<GameManager>();
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        TimeLeft = timeLimit;
    }

    void OnDestroy()
    {
        if (player != null) player.Died -= OnPlayerDied;
        if (Instance == this) Instance = null;
    }

    void Update()
    {
        if (player == null && PlayerHealth.Instance != null)
        {
            player = PlayerHealth.Instance;
            playerController = player.GetComponent<PlayerController>();
            player.Died += OnPlayerDied;
        }

        if (State != GameState.Playing)
        {
            if (Input.GetKeyDown(restartKey)) Restart();
            return;
        }

        if (timeLimit > 0f)
        {
            TimeLeft = Mathf.Max(0f, TimeLeft - Time.deltaTime);
            if (TimeLeft <= 0f) End(GameState.Lost);
        }
    }

    public void RegisterDelivery()
    {
        if (State != GameState.Playing) return;

        Delivered++;
        DeliveryChanged?.Invoke(Delivered, targetDeliveries);
        if (Delivered >= targetDeliveries) End(GameState.Won);
    }

    void OnPlayerDied()
    {
        End(GameState.Lost);
    }

    void End(GameState result)
    {
        if (State != GameState.Playing) return;

        State = result;
        if (playerController != null) playerController.SetControlEnabled(false);
        StateChanged?.Invoke(State);
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex >= 0
            ? SceneManager.GetActiveScene().buildIndex
            : 0);
    }

    void OnGUI()
    {
        if (!showHud) return;

        if (labelStyle == null)
        {
            labelStyle = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold };
            bigStyle = new GUIStyle(labelStyle) { fontSize = 48, alignment = TextAnchor.MiddleCenter };
            hintStyle = new GUIStyle(labelStyle) { alignment = TextAnchor.MiddleCenter };
        }

        GUIStyle label = labelStyle;
        float y = 10f;

        if (player != null)
        {
            GUI.Label(new Rect(10f, y, 400f, 30f), "Health: " + Mathf.CeilToInt(player.Health) + " / " + Mathf.CeilToInt(player.maxHealth), label);
            y += 28f;

            PlayerController controller = playerController;
            if (controller != null)
            {
                int percent = controller.MaxStamina > 0f ? Mathf.RoundToInt(100f * controller.Stamina / controller.MaxStamina) : 0;
                GUI.Label(new Rect(10f, y, 400f, 30f), "Stamina: " + percent + "%", label);
                y += 28f;
            }
        }

        GUI.Label(new Rect(10f, y, 400f, 30f), "Cabbages: " + Delivered + " / " + targetDeliveries, label);
        y += 28f;

        if (timeLimit > 0f)
            GUI.Label(new Rect(10f, y, 400f, 30f), "Time: " + Mathf.CeilToInt(TimeLeft), label);

        if (State == GameState.Playing) return;

        Rect center = new Rect(0f, Screen.height * 0.5f - 60f, Screen.width, 70f);

        GUI.Label(center, State == GameState.Won ? "PRAXE SURVIVED!" : "PRAXADO!", bigStyle);
        center.y += 70f;
        GUI.Label(center, "Press " + restartKey + " to restart", hintStyle);
    }
}
