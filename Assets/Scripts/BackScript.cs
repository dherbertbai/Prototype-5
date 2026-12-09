using UnityEngine;

public class BackScript : MonoBehaviour
{
    public GameObject menu;
    public GameObject options;
    public void Back()
    {
        menu.SetActive(true);
        options.SetActive(false);
    }
}
