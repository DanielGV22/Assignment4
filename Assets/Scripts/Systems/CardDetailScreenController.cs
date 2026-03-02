using UnityEngine;

public class CardDetailScreenController : MonoBehaviour
{
    public CardView detailCardView;

    public void Show(CardData card, ThemeData theme, LanguageData language)
    {
        if (detailCardView == null)
        {
            Debug.LogError("[CardDetailScreenController] detailCardView not assigned.");
            return;
        }

        detailCardView.Setup(card, theme, language, null);
    }
}