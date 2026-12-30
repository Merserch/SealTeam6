using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class IndKeysScript : MonoBehaviour
{
    public Key keyTrigger;

    public GameObject crushPrefab;

    [Header("The Sprite of tha falling Key")]
    public Sprite keycap;

    private PressedKey fallingKeyScript;
    private GameObject fallingKey;

    public GameObject injuredKey;

    private bool keyIsInjured;

    public Slider reparingSlider;

    [HideInInspector] public enum indKeyState{healthy, injured}
    [HideInInspector] public indKeyState keyState;

    void Start()
    {
        keyState = indKeyState.healthy;
    }

    void Update()
    {
        if (fallingKeyScript == null)
        {
            //do nothing
            return;
        }

        if (fallingKeyScript.canBeDestroyed)
        {
            Destroy(fallingKey);
        }

        if (keyIsInjured == true)
        {
            //how to heal it
            if (Keyboard.current[keyTrigger].isPressed)
            {
                reparingSlider.value += 1.5f * Time.deltaTime;

                if (reparingSlider.value == reparingSlider.maxValue)
                {
                    //key has been healed
                    injuredKey.SetActive(false);
                    keyState = indKeyState.healthy;
                    SpawnCrusher();

                    keyIsInjured = false;
                    reparingSlider.value = 0;
                }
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
                break;
        }


        
    }

}
