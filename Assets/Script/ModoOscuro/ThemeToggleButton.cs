using UnityEngine;

public class ThemeToggleButton : MonoBehaviour
{
    public void OnToggleTheme()
    {
        ThemeManager.Instance.ToggleTheme();
    }
}