using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RoundController : MonoBehaviour
{
    public Slider numberOfBugSlider;

    public float spawnRate;

    public List<GameObject> defaultBugPrefab;

    public GameObject[] spawnLocations;

    public GameObject bugPregab;

    private float t = 0;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        numberOfBugSlider.value = defaultBugPrefab.Count;

        
        t += Time.deltaTime;
        if (t > spawnRate)
        {
            //choose a random spawn location
            int spawnPos = Random.Range(0, spawnLocations.Length);
            GameObject spawnedBug = Instantiate(bugPregab, spawnLocations[spawnPos].transform.position, Quaternion.identity);
            defaultBugPrefab.Add(spawnedBug);
            t = 0;
        }
    }
}
