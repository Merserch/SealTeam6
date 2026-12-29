using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Unity.VisualScripting;

public class RoundController : MonoBehaviour
{
    [Header("Scripts Needed")]
    public AudioManager audioScript;

    //list and arraylist
    [Header("List of all bugs")]
    public List<GameObject> bugs;

    [Header("Bug Spawn Locations")]
    public GameObject[] spawnLocations;

    //prefabs
    [Header("Bug Prefabs")]
    public GameObject defaultBug;
    public GameObject armourBug;

    //the script for gamestate
    [Header("GameState Script")]
    public GameState gameStateScript;

    //this will change based on the values set in gamestate
    private int numberOfWaves;
    private int timeBetweenWaves;
    private int bugInWaves;
    private float minTimeBetweenWaves;
    private float maxTimeBetweenWaves;
    private int percentOfSpawningDefaultBug;
    private int percentOfSpawningArmourBug;

    [Header("Round One Variables")]
    public int numberOfWavesRoundOne;
    public float minTimeBetweenWavesRoundOne;
    public float maxTimeBetweenWavesRoundOne;
    public int bugInWavesRoundOne;
    public int maxNumberOfKeysBrokenRoundOne;
    [Header("Make these int out of 10 and add to 10 please")]
    public int percentOfSpawningDefaultBugRoundOne;
    public int percentOfSpawningArmourBugRoundOne;

    [Header("Round Two Variables")]
    public int numberOfWavesRoundTwo;
    public float minTimeBetweenWavesRoundTwo;
    public float maxTimeBetweenWavesRoundTwo;
    public int bugInWavesRoundTwo;
    public int maxNumberOfKeysBrokenRoundTwo;
    [Header("Make these int out of 10 and add to 10 please")]
    public int percentOfSpawningDefaultBugRoundTwo;
    public int percentOfSpawningArmourBugRoundTwo;

    [Header("Round Three Variables")]
    public int numberOfWavesRoundThree;
    public float minTimeBetweenWavesRoundThree;
    public float maxTimeBetweenWavesRoundThree;
    public int bugInWavesRoundThree;
    public int maxNumberOfKeysBrokenRoundThree;
    [Header("Make these int out of 10 and add to 10 please")]
    public int percentOfSpawningDefaultBugRoundThree;
    public int percentOfSpawningArmourBugRoundThree;

    //used for tracking the waves
    private int currentWave;
    private float timeUntilNextWave;
    private float timeSinceLastWave;

    void Start()
    {
        timeSinceLastWave = 0;
        
    }

    // Update is called once per frame
    void Update()
    {
        timeSinceLastWave += Time.deltaTime;

        if (timeSinceLastWave >= timeUntilNextWave && currentWave < numberOfWaves + 1)
        {
            currentWave++;
            Debug.Log(currentWave);
            if (currentWave >= numberOfWaves + 1)
            {
                //dont spawn anymore waves, if there are no more bugs, enter transition gamestate
                Debug.Log("no more spawning bugs");
            }
            else
            {
                timeSinceLastWave = 0;
                StartCoroutine(SpawningBugs());
            }
        }

        //if the waves are complete and all bugs are dead, go to transitional page
        if (currentWave > numberOfWaves)
        {
            if (bugs.Count == 0) //all bugs have been destroyed
            {
                Debug.Log("all bugs are dead");
                gameStateScript.currentGameState = GameState.GameStates.transition;
                gameStateScript.OnGameStateSwitch();
            }
        }


        //if the space is null (meaning the bug has been destroyed) remove that slot
        for (int i = bugs.Count - 1; i >= 0; --i)
        {
            if (bugs[i] == null)
            {
                bugs.Remove(bugs[i]);
            }
        }  
    }

    public void OnRoundStart() //sets the conditions for the round
    {
        switch (gameStateScript.currentGameState)
        {
            case GameState.GameStates.roundOne:

                numberOfWaves = numberOfWavesRoundOne; //waves in a round

                minTimeBetweenWaves = minTimeBetweenWavesRoundOne; //the minimum time between rounds
                maxTimeBetweenWaves = maxTimeBetweenWavesRoundOne; //the maximum time between rounds

                bugInWaves = bugInWavesRoundOne; //the amount of bugs in each individual wave

                //the percent of spawning each kind of bug (Out of 10, integers)
                percentOfSpawningDefaultBug = percentOfSpawningDefaultBugRoundOne; //default bug
                percentOfSpawningArmourBug = percentOfSpawningArmourBugRoundOne; //armour bug

                timeUntilNextWave = 0; //this is set to 0 so the first wave spawns right away
                currentWave = 0; //reset wave counter

                break;

            case GameState.GameStates.roundTwo:
                numberOfWaves = numberOfWavesRoundTwo;
                minTimeBetweenWaves = minTimeBetweenWavesRoundTwo;
                maxTimeBetweenWaves = maxTimeBetweenWavesRoundTwo;
                bugInWaves = bugInWavesRoundTwo;

                //the percent of spawning each kind of bug (Out of 10, integers)
                percentOfSpawningDefaultBug = percentOfSpawningDefaultBugRoundTwo; //default bug
                percentOfSpawningArmourBug = percentOfSpawningArmourBugRoundTwo; //armour bug

                timeUntilNextWave = 0; //this is set to 0 so the first wave spawns right away
                currentWave = 0; //reset wave counter

                break;

            case GameState.GameStates.roundThree:
                numberOfWaves = numberOfWavesRoundThree;
                minTimeBetweenWaves = minTimeBetweenWavesRoundThree;
                maxTimeBetweenWaves = maxTimeBetweenWavesRoundThree;
                bugInWaves = bugInWavesRoundThree;

                //the percent of spawning each kind of bug (Out of 10, integers)
                percentOfSpawningDefaultBug = percentOfSpawningDefaultBugRoundThree; //default bug
                percentOfSpawningArmourBug = percentOfSpawningArmourBugRoundThree; //armour bug

                timeUntilNextWave = 0; //this is set to 0 so the first wave spawns right away
                currentWave = 0; //reset wave counter

                break;
        }
    }

    public IEnumerator SpawningBugs()
    {
        timeUntilNextWave = Random.Range(minTimeBetweenWaves, maxTimeBetweenWaves + 0.1f);

        for (int i = 0; i < bugInWaves; i++)
        {
            int spawnPos = Random.Range(0, spawnLocations.Length);
            GameObject spawnedBug = Instantiate(defaultBug, spawnLocations[spawnPos].transform.position, Quaternion.identity);
            AntAI spawnedBugScript = spawnedBug.GetComponent<AntAI>();
            spawnedBugScript.audioScript = audioScript;
            bugs.Add(spawnedBug);

            // bugs spawned per wave / time to next wave (-0.5 to give a breather until the next wave) = the delay between bug spawns
            yield return new WaitForSeconds((timeUntilNextWave - 0.5f) / bugInWaves);
           
        }
        yield return null;

    }

}
