using UnityEngine;

public class CardListScreenController : MonoBehaviour
{
    [Header("Data")]
    private CardList cardList;
    private ThemeData theme;
    private LanguageData language;

    [Header("UI")]
    public Transform contentParent;
    public CardView cardPrefab;

    [Header("Navigation")]
    public ScreenManager screenManager;
    public CardDetailScreenController detailController;

    private void OnEnable()
    {
        if (App.Instance == null || App.Instance.Config == null)
        {
            Debug.LogError("[CardListScreenController] App/AppConfig not found.");
            return;
        }

        cardList = App.Instance.Config.cardList;
        theme = App.Instance.Config.theme;
        language = App.Instance.Config.language;

        Refresh();
    }

    public void Refresh()
    {
        if (contentParent == null || cardPrefab == null)
        {
            Debug.LogError("[CardListScreenController] Missing contentParent or cardPrefab.");
            return;
        }

        // Clear existing
        for (int i = contentParent.childCount - 1; i >= 0; i--)
            Destroy(contentParent.GetChild(i).gameObject);

        if (cardList == null || cardList.cardResourcePaths == null || cardList.cardResourcePaths.Count == 0)
        {
            Debug.LogWarning("[CardListScreenController] Card list is empty or not assigned.");
            return;
        }

        foreach (var path in cardList.cardResourcePaths)
        {
            var card = cardList.GetCard(path);
            if (card == null) continue;

            var view = Instantiate(cardPrefab, contentParent);
            view.Setup(card, theme, language, OnCardClicked);
        }
    }

    private void OnCardClicked(CardData card)
    {
        if (detailController != null)
            detailController.Show(card, theme, language);

        screenManager?.OpenCardDetail();
    }
}