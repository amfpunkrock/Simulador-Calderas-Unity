using UnityEngine;
using UnityEngine.UI;

public class ThemeElement : MonoBehaviour
{
    public Color lightColor = Color.white;
    public Color darkColor = Color.black;

    public Graphic uiElement;

    private void Start()
    {
        if (uiElement == null)
            uiElement = GetComponent<Graphic>();

        UpdateTheme(ThemeManager.Instance.isDarkMode);
    }

    public void UpdateTheme(bool isDark)
    {
        if (uiElement != null)
            uiElement.color = isDark ? darkColor : lightColor;
    }
}