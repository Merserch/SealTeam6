using UnityEngine;
using UnityEngine.InputSystem;

public class IndKeysScript : MonoBehaviour
{
    public Key keyTrigger;

    public GameObject crushPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SpawnCrusher()
    {
        Instantiate(crushPrefab, transform.position, Quaternion.identity);
    }
}
