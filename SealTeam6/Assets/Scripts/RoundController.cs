using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Unity.VisualScripting;

public class RoundController : MonoBehaviour
{
    [Header("Scripts Needed")]
    public AudioManager audioScript;
    public InputTracker inputScript;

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
    private float minTimeBetweenWaves;
    private float maxTimeBetweenWaves;
    private int numberOfDefaultBugsPerWave;
    private int numberOfArmourBugsPerWave;

    [Header("Round One Variables")]
    public int numberOfWavesRoundOne;
    public float minTimeBetweenWavesRoundOne;
    public float maxTimeBetweenWavesRoundOne;
    public int maxNumberOfKeysBrokenRoundOne;
    [Header("How many of each bug type per wave")]
    public int numberOfDefaultBugsPerWaveRoundOne;
    public int numberOfArmourBugsPerWaveRoundOne;

    [Header("Round Two Variables")]
    public int numberOfWavesRoundTwo;
    public float minTimeBetweenWavesRoundTwo;
    public float maxTimeBetweenWavesRoundTwo;
    public int maxNumberOfKeysBrokenRoundTwo;
    [Header("How many of each bug type per wave")]
    public int numberOfDefaultBugsPerWaveRoundTwo;
    public int numberOfArmourBugsPerWaveRoundTwo;

    [Header("Round Three Variables")]
    public int numberOfWavesRoundThree;
    public float minTimeBetweenWavesRoundThree;
    public float maxTimeBetweenWavesRoundThree;
    public int maxNumberOfKeysBrokenRoundThree;
    [Header("How many of each bug type per wave")]
    public int numberOfDefaultBugsPerWaveRoundThree;
    public int numberOfArmourBugsPerWaveRoundThree;

    //used for tracking the waves
    private int currentWave;
    private float timeUntilNextWave;
    private float timeSinceLastWave;
    private int numberOfDefaultBugsSpawned;
    private int numberOfArmourBugsSpawned;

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
                //reset all the numbers for the waves
                numberOfDefaultBugsSpawned = 0;
                numberOfArmourBugsSpawned = 0;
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

                //add a few second gap here with coroutine  (maybe particle effects too?)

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

                //how many of each bug type per wave
                numberOfDefaultBugsPerWave = numberOfDefaultBugsPerWaveRoundOne; //default bug
                numberOfArmourBugsPerWave = numberOfArmourBugsPerWaveRoundOne; //armour bug

                timeUntilNextWave = 0; //this is set to 0 so the first wave spawns right away
                currentWave = 0; //reset wave counter

                break;

            case GameState.GameStates.roundTwo:
                numberOfWaves = numberOfWavesRoundTwo;
                minTimeBetweenWaves = minTimeBetweenWavesRoundTwo;
                maxTimeBetweenWaves = maxTimeBetweenWavesRoundTwo;

                //how many of each bug type per wave
                numberOfDefaultBugsPerWave = numberOfDefaultBugsPerWaveRoundTwo; //default bug
                numberOfArmourBugsPerWave = numberOfArmourBugsPerWaveRoundTwo; //armour bug

                timeUntilNextWave = 0; //this is set to 0 so the first wave spawns right away
                currentWave = 0; //reset wave counter

                break;

            case GameState.GameStates.roundThree:
                numberOfWaves = numberOfWavesRoundThree;
                minTimeBetweenWaves = minTimeBetweenWavesRoundThree;
                maxTimeBetweenWaves = maxTimeBetweenWavesRoundThree;

                //how many of each bug type per wave
                numberOfDefaultBugsPerWave = numberOfDefaultBugsPerWaveRoundThree; //default bug
                numberOfArmourBugsPerWave = numberOfArmourBugsPerWaveRoundThree; //armour bug

                timeUntilNextWave = 0; //this is set to 0 so the first wave spawns right away
                currentWave = 0; //reset wave counter

                break;
        }
    }

    public IEnumerator SpawningBugs()
    {
        timeUntilNextWave = Random.Range(minTimeBetweenWaves, maxTimeBetweenWaves + 0.1f);

        for (int i = 0; i < (numberOfArmourBugsPerWave + numberOfDefaultBugsPerWave); i++)
        {
            int defaultBugSpawnPos = Random.Range(0, spawnLocations.Length);

            if (numberOfDefaultBugsSpawned < numberOfDefaultBugsPerWave) //spawn DEFAULT BUG
            {
                numberOfDefaultBugsSpawned++;
                GameObject spawnedBug = Instantiate(defaultBug, spawnLocations[defaultBugSpawnPos].transform.position, Quaternion.identity);
                AntAI spawnedBugScript = spawnedBug.GetComponent<AntAI>();
                spawnedBugScript.audioScript = audioScript;
                spawnedBugScript.inputScript = inputScript;

                bugs.Add(spawnedBug);
            }

            int armourBugspawnPos = Random.Range(0, spawnLocations.Length);

            if (numberOfArmourBugsSpawned < numberOfArmourBugsPerWave)
            {
                numberOfArmourBugsSpawned++;
                GameObject spawnedArmourBug = Instantiate(armourBug, spawnLocations[defaultBugSpawnPos].transform.position, Quaternion.identity);
                ArmourAntAI spawnedBugScript = spawnedArmourBug.GetComponent<ArmourAntAI>();
                spawnedBugScript.audioScript = audioScript;
                spawnedBugScript.inputScript = inputScript;

                bugs.Add(spawnedArmourBug);
            }

            
            // bugs spawned per wave / time to next wave (-0.5 to give a breather until the next wave) = the delay between bug spawns
            yield return new WaitForSeconds((timeUntilNextWave - 0.5f) / (numberOfArmourBugsPerWave + numberOfDefaultBugsPerWave));
           
        }
        yield return null;

    }

}
