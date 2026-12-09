using UnityEngine;

public class SettingsScript : MonoBehaviour
{
    public GameObject menu;
    public GameObject options;
    public void Settings()
    {
        options.SetActive(true);
        menu.SetActive(false);
    }
}
