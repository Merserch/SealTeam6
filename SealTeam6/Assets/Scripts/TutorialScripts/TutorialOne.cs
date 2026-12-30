using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class TutorialOne : MonoBehaviour
{
    public GameObject bugToDestroy;

    public UnityEvent StartRoundOne;

    private bool buttonClicked;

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
                AntAI bugScript = bugToDestroy.GetComponent<AntAI>();
                bugScript.OnSquish();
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
