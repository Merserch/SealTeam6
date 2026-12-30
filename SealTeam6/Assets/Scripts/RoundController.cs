using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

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
    
    //Bug Stats
    private float deafultBugAttackMinTime;
    private float deafultBugAttackMaxTime;

    private float armourBugMinAttackTime;
    private float armourBugMaxAttackTime;

    [Header("Player Lives")]
    public int playerLives;

    //ROUND ONE
    [Header("Round One Variables")]
    public int numberOfWavesRoundOne;
    public float minTimeBetweenWavesRoundOne;
    public float maxTimeBetweenWavesRoundOne;
    [Header("How many of each bug type per wave")]
    public int numberOfDefaultBugsPerWaveRoundOne;
    public int numberOfArmourBugsPerWaveRoundOne;
    [Header("Bug Stats for the round")]
    public float deafultBugAttackMinTimeRoundOne;
    public float deafultBugAttackMaxTimeRoundOne;
    public float armourBugMinAttackTimeRoundOne;
    public float armourBugMaxAttackTimeRoundOne;

    [Space]

    //ROUND TWO
    [Header("Round Two Variables")]
    public int numberOfWavesRoundTwo;
    public float minTimeBetweenWavesRoundTwo;
    public float maxTimeBetweenWavesRoundTwo;
    [Header("How many of each bug type per wave")]
    public int numberOfDefaultBugsPerWaveRoundTwo;
    public int numberOfArmourBugsPerWaveRoundTwo;
    [Header("Bug Stats for the round")]
    public float deafultBugAttackMinTimeRoundTwo;
    public float deafultBugAttackMaxTimeRoundTwo;
    public float armourBugMinAttackTimeRoundTwo;
    public float armourBugMaxAttackTimeRoundTwo;

    [Space]

    //ROUND THREE
    [Header("Round Three Variables")]
    public int numberOfWavesRoundThree;
    public float minTimeBetweenWavesRoundThree;
    public float maxTimeBetweenWavesRoundThree;
    [Header("How many of each bug type per wave")]
    public int numberOfDefaultBugsPerWaveRoundThree;
    public int numberOfArmourBugsPerWaveRoundThree;
    [Header("Bug Stats for the round")]
    public float deafultBugAttackMinTimeRoundThree;
    public float deafultBugAttackMaxTimeRoundThree;
    public float armourBugMinAttackTimeRoundThree;
    public float armourBugMaxAttackTimeRoundThree;


    //used for tracking the waves
    private int currentWave;
    private float timeUntilNextWave;
    private float timeSinceLastWave;
    private int numberOfDefaultBugsSpawned;
    private int numberOfArmourBugsSpawned;

    [Header("Controller for the slider")]
    public Slider slider;
    [HideInInspector] public int destroyedKeys;

    void Start()
    {
        timeSinceLastWave = 0;
        
    }

    // Update is called once per frame
    void Update()
    {
        //Slider Controller
        slider.maxValue = playerLives;
        slider.value = destroyedKeys;

        if (destroyedKeys == playerLives)
        {
            //fail state
        }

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

                //bug stats
                deafultBugAttackMinTime = deafultBugAttackMinTimeRoundOne;
                deafultBugAttackMaxTime = deafultBugAttackMaxTimeRoundOne;

                armourBugMinAttackTime = armourBugMinAttackTimeRoundOne;
                armourBugMaxAttackTime = armourBugMaxAttackTimeRoundOne;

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

                //bug stats
                deafultBugAttackMinTime = deafultBugAttackMinTimeRoundTwo;
                deafultBugAttackMaxTime = deafultBugAttackMaxTimeRoundTwo;

                armourBugMinAttackTime = armourBugMinAttackTimeRoundTwo;
                armourBugMaxAttackTime = armourBugMaxAttackTimeRoundTwo;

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

                //bug stats
                deafultBugAttackMinTime = deafultBugAttackMinTimeRoundThree; //default bug
                deafultBugAttackMaxTime = deafultBugAttackMaxTimeRoundThree; //default bug

                armourBugMinAttackTime = armourBugMinAttackTimeRoundThree; //armour bug
                armourBugMaxAttackTime = armourBugMaxAttackTimeRoundThree; //armour bug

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

                //give bugs the audio and input script
                spawnedBugScript.audioScript = audioScript;
                spawnedBugScript.inputScript = inputScript;

                //give bugs their stats
                spawnedBugScript.minTimeUntilAttack = deafultBugAttackMinTime;
                spawnedBugScript.maxTimeUntilAttack = deafultBugAttackMaxTime;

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
