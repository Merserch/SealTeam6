using UnityEngine;
using UnityEngine.InputSystem;

public class IndKeysScript : MonoBehaviour
{
    public Key keyTrigger;

    public GameObject crushPrefab;

    [Header("The Sprite of tha falling Key")]
    public Sprite keycap;

    private PressedKey fallingKeyScript;
    private GameObject fallingKey;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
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
    }

    public void SpawnCrusher()
    {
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
    }
}
