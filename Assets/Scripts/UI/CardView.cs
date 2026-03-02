using UnityEngine;
using UnityEngine.UI;

public class CardView : MonoBehaviour
{
    [Header("UI Refs")]
    public Image artImage;
    public Text nameText;
    public Text descText;
    public Text statsText;
    public Button button;

    private CardData card;

    public void Setup(
        CardData cardData,
        ThemeData theme,
        LanguageData language,
        System.Action<CardData> onClicked)
    {
        if (cardData == null)
        {
            Debug.LogError("[CardView] Setup called with null CardData.");
            gameObject.SetActive(false);
            return;
        }

        card = cardData;

        // Visual
        if (artImage != null) artImage.sprite = card.image;

        // Localization (LocKey -> text)
        if (language != null)
        {
            if (nameText != null) nameText.text = language.GetText(card.locNameKey);
            if (descText != null) descText.text = language.GetText(card.locDescriptionKey);
        }
        else
        {
            if (nameText != null) nameText.text = card.locNameKey;
            if (descText != null) descText.text = card.locDescriptionKey;
        }

        // Stats
        if (statsText != null)
            statsText.text = $"Type: {card.type} | Cost: {card.cost} | ATK: {card.attack} | DEF: {card.defense}";

        ApplyTheme(theme);

        // Click handling
        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onClicked?.Invoke(card));
        }
    }

    private void ApplyTheme(ThemeData theme)
    {
        if (theme == null) return;

        // Regular text
        if (descText != null)
        {
            if (theme.regularFontType != null) descText.font = theme.regularFontType;
            descText.color = theme.regularFontColor;
        }

        if (statsText != null)
        {
            if (theme.regularFontType != null) statsText.font = theme.regularFontType;
            statsText.color = theme.regularFontColor;
        }

        // Special text
        if (nameText != null)
        {
            if (theme.specialFontType != null) nameText.font = theme.specialFontType;
            nameText.color = theme.specialFontColor;
        }

        // Button style
        if (button != null && theme.regularButtonSprite != null)
        {
            var img = button.GetComponent<Image>();
            if (img != null) img.sprite = theme.regularButtonSprite;
        }
    }
}