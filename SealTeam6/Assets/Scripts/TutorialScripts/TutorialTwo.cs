using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static IndKeysScript;

public class TutorialTwo : MonoBehaviour
{
    public GameObject pressedKey;
    public Slider slider;
    public UnityEvent StartRoundTwo;
    public GameObject repairAnim;

    

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.sKey.isPressed)
        {
            slider.value += 1 * Time.deltaTime;
            repairAnim.SetActive(true);

            if (slider.value >= slider.maxValue)
            {
                repairAnim.SetActive(false);
                pressedKey.SetActive(false);

                StartCoroutine(WaitOneSecond());
            }
        }


    }
    public IEnumerator WaitOneSecond()
    {
        yield return new WaitForSeconds(1.5f);
        StartRoundTwo.Invoke();
    }
}
