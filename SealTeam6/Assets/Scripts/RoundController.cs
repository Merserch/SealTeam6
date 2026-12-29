using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RoundController : MonoBehaviour
{
    //the ui slider
    public Slider numberOfBugSlider;

    //time between bug spawns
    public float spawnRate;

    //list and arraylist
    public List<GameObject> defaultBugs;
    public GameObject[] spawnLocations;

    //prefabs
    public GameObject bugPregab;

    //timer
    private float t = 0;

    public GameState gameStateScript;

    //create thing for a timer
    //when timer is up change gamestate to transition where the level is increased


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //if the space is null (meaning the bug has been destroyed) remove that slot
        for (int i = defaultBugs.Count - 1; i >= 0; --i)
        {
            if (defaultBugs[i] == null)
            {
                defaultBugs.Remove(defaultBugs[i]);
            }
        }

        numberOfBugSlider.value = defaultBugs.Count;

        
        t += Time.deltaTime;
        if (t > spawnRate)
        {
            //choose a random spawn location
            int spawnPos = Random.Range(0, spawnLocations.Length);
            GameObject spawnedBug = Instantiate(bugPregab, spawnLocations[spawnPos].transform.position, Quaternion.identity);
            defaultBugs.Add(spawnedBug);
            t = 0;
        }

        if (defaultBugs.Count >= numberOfBugSlider.value)
        {
            //switch gamestate script to failstate
        }
    }
}
