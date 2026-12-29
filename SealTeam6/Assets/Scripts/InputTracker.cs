using UnityEngine;
using UnityEngine.InputSystem;

public class InputTracker : MonoBehaviour
{
    public GameObject[] keys;


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //if no keys are being pressed, dont continue
        if (Keyboard.current == null)
        {
            return;
        }

        //checks all keys in the array 
        for (int i = 0; i < keys.Length; i++)
        {
            IndKeysScript keyScript = keys[i].GetComponent<IndKeysScript>();

            //if the key pressed matches any of the keys in the arraylist, do a debug log and trigger their function
            if (Keyboard.current[keyScript.keyTrigger].wasPressedThisFrame)
            {
                //Debug.Log("you pressed " + keyScript.keyTrigger);
                keyScript.SpawnCrusher();
            }
        }
         

           

    }
}
