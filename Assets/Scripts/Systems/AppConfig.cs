using UnityEngine;

[CreateAssetMenu(fileName = "AppConfig", menuName = "App/App Config")]
public class AppConfig : ScriptableObject
{
    [Header("Core Data")]
    public CardList cardList;
    public ThemeData theme;
    public LanguageData language;
}