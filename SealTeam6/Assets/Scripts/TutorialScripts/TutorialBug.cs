using UnityEngine;

public class TutorialBug : MonoBehaviour
{
    public GameObject deadSprite;
    public GameObject squishDefaultBugPrefab;

    public AudioManager audioScript;

    public void OnSquish()
    {
        //do something
        Instantiate(deadSprite, transform.position, Quaternion.identity);
        Instantiate(squishDefaultBugPrefab, transform.position, Quaternion.identity);

        audioScript.SFXSquish();
    }
}
