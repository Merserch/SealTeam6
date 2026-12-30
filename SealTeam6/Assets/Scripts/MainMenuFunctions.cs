using UnityEngine;

public class MainMenuFunctions : MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject credits;

    public GameObject settings;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void BackToMainMenu()
    {
        credits.SetActive(false);
        settings.SetActive(false);
        mainMenu.SetActive(true);
    }

    public void ToCredits()
    {
        credits.SetActive(true);
        mainMenu.SetActive(false);
    }

    public void ToSettings()
    {
        settings.SetActive(true);
        mainMenu.SetActive(false);
    }
}
