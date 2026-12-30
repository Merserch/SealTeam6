using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class TutorialOne : MonoBehaviour
{
    public GameObject bugToDestroy;

    public UnityEvent StartRoundOne;

    [HideInInspector] public bool buttonClicked;

    void Start()
    {
        buttonClicked = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (buttonClicked == false)
        {
            if (Keyboard.current.sKey.wasPressedThisFrame)
            {
                TutorialBug bugScript = bugToDestroy.GetComponent<TutorialBug>();
                bugScript.OnSquish();
                bugToDestroy.SetActive(false);
                StartCoroutine(WaitOneSecond());
            }
        }
        
    }

    public IEnumerator WaitOneSecond()
    {
        yield return new WaitForSeconds(2.5f);
        StartRoundOne.Invoke();
    }
}
