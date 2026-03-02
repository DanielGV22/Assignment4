using UnityEngine;

public class App : MonoBehaviour
{
    public static App Instance { get; private set; }

    public AppConfig Config { get; private set; }

    [SerializeField] private string configResourcePath = "AppConfig_Default";

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Config = Resources.Load<AppConfig>(configResourcePath);
        if (Config == null)
            Debug.LogError($"[App] Missing AppConfig at Resources path: \"{configResourcePath}\"");

        if (Config != null)
        {
            if (Config.cardList == null) Debug.LogError("[App] AppConfig missing CardList reference.", Config);
            if (Config.theme == null) Debug.LogError("[App] AppConfig missing Theme reference.", Config);
            if (Config.language == null) Debug.LogError("[App] AppConfig missing Language reference.", Config);
        }
    }
}