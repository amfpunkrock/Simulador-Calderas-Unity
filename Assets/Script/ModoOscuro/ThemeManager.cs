using UnityEngine;

public class ThemeManager : MonoBehaviour
{
    public static ThemeManager Instance;
    public bool isDarkMode = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ToggleTheme()
    {
        isDarkMode = !isDarkMode;
        ApplyThemeToScene();
    }

    public void ApplyThemeToScene()
    {
        ThemeElement[] elements = FindObjectsOfType<ThemeElement>(true);
        foreach (var element in elements)
        {
            element.UpdateTheme(isDarkMode);
        }
    }
}