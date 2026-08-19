using UnityEngine;

public class ThemeManager : MonoBehaviour
{
    public SpriteRenderer backgroundSprite;
    public SpriteRenderer backgroundSprite2; // your second scrolling background copy
    public SpriteRenderer groundSprite;

    private int lastTheme = -1;

    void Update()
    {
        int theme = (ScoreManager.score / 5) % 3; // cycles 0,1,2,0,1,2...

        if (theme != lastTheme)
        {
            lastTheme = theme;
            ApplyTheme(theme);
        }
    }

    void ApplyTheme(int theme)
    {
        Color bgColor;
        Color groundColor;

        if (theme == 0) // Day
        {
            bgColor = Color.white;
            groundColor = Color.white;
        }
        else if (theme == 1) // Sunset
        {
            bgColor = new Color(1f, 0.7f, 0.5f);
            groundColor = new Color(1f, 0.8f, 0.6f);
        }
        else // Night
        {
            bgColor = new Color(0.3f, 0.35f, 0.6f);
            groundColor = new Color(0.4f, 0.4f, 0.55f);
        }

        if (backgroundSprite != null) backgroundSprite.color = bgColor;
        if (backgroundSprite2 != null) backgroundSprite2.color = bgColor;
        if (groundSprite != null) groundSprite.color = groundColor;
    }
}