using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class IndKeysScript : MonoBehaviour
{
    public Key keyTrigger;

    public GameObject crushPrefab;

    [Header("The Sprite of the falling Key")]
    public Sprite keycap;

    private PressedKey fallingKeyScript;
    private GameObject fallingKey;

    public GameObject injuredKey;

    private bool keyIsInjured;

    public Slider reparingSlider;

    public RoundController roundControllerScript;

    public GameObject reparingAnimation;

    [HideInInspector] public enum indKeyState{healthy, injured}
     public indKeyState keyState;

    void Start()
    {
        keyState = indKeyState.healthy;
    }

    void Update()
    {
        if (fallingKey != null && fallingKeyScript.canBeDestroyed)
        {
            Destroy(fallingKey);
        }

        //healing the key
        if (keyIsInjured && Keyboard.current[keyTrigger].isPressed)
        {
            reparingSlider.value += 1 * Time.deltaTime;
            reparingAnimation.SetActive(true);

            if (reparingSlider.value >= reparingSlider.maxValue)
            {
                reparingAnimation.SetActive(false);
                injuredKey.SetActive(false);
                keyState = indKeyState.healthy;
                keyIsInjured = false;
                reparingSlider.value = 0;

                //round controller . destroyedKeys --
                roundControllerScript.destroyedKeys--;
            }
        }
    }

    public void SpawnCrusher()
    {
        switch (keyState)
        {
            case indKeyState.healthy:

                if (fallingKey != null)
                {
                    return;
                }
                else
                {
                    fallingKeyScript = crushPrefab.GetComponent<PressedKey>();

                    fallingKey = Instantiate(crushPrefab, transform.position, Quaternion.identity);

                    SpriteRenderer keySR = fallingKey.GetComponent<SpriteRenderer>();
                    keySR.sprite = keycap;
                }

                break;

            case indKeyState.injured:
                //do injured stuff
                keyIsInjured = true;
                reparingSlider.value = 0;
                injuredKey.SetActive(true);

                //tell roundcontroller that this key is injured
                //round controller . destroyedKeys ++
                roundControllerScript.destroyedKeys++;
                break;
        }


        
    }

}
