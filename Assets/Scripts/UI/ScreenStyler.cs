using UnityEngine;
using UnityEngine.UI;

public class ScreenStyler : MonoBehaviour
{
    [Header("Optional: Loc Keys for text elements")]
    public Text[] regularTexts;
    public Text[] specialTexts;

    [Header("Optional: Buttons to style")]
    public Button[] buttons;

    private void OnEnable()
    {
        if (App.Instance == null || App.Instance.Config == null) return;

        var theme = App.Instance.Config.theme;

        ApplyTheme(theme);
    }

    private void ApplyTheme(ThemeData theme)
    {
        if (theme == null) return;

        if (regularTexts != null)
        {
            foreach (var t in regularTexts)
            {
                if (t == null) continue;
                if (theme.regularFontType != null) t.font = theme.regularFontType;
                t.color = theme.regularFontColor;
            }
        }

        if (specialTexts != null)
        {
            foreach (var t in specialTexts)
            {
                if (t == null) continue;
                if (theme.specialFontType != null) t.font = theme.specialFontType;
                t.color = theme.specialFontColor;
            }
        }

        if (buttons != null)
        {
            foreach (var b in buttons)
            {
                if (b == null) continue;

                var img = b.GetComponent<Image>();
                if (img != null && theme.regularButtonSprite != null)
                    img.sprite = theme.regularButtonSprite;
            }
        }
    }
}