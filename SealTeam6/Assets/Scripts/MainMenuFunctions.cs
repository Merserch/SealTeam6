using UnityEngine;

public class MainMenuFunctions : MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject credits;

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
        mainMenu.SetActive(true);
    }

    public void ToCredits()
    {
        credits.SetActive(true);
        mainMenu.SetActive(false);
    }
}
