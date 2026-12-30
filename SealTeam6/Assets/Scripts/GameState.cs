using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameState : MonoBehaviour
{
    [Header("GameObject Scripts are attatched to")]
    public GameObject RoundControllerGameObject;

    [Header("GameObjects that will become visible at the designated time")]
    public GameObject playerUI;
    public GameObject failState;
    public GameObject introduction;
    public GameObject transitionOne;
    public GameObject transitionTwo;
    public GameObject transitionThree;
    public GameObject transitionFour;
    public GameObject highScoreCounter;
    public GameObject currentScoreCounter;


    [Header("The Tutorials")]
    public GameObject tutorialOne;
    public GameObject tutorialTwo;
    public GameObject inputScriptHolder;

    public AudioManager audioScript;

    int transitionNumber;
    [HideInInspector] public float highscoreCounterNumber;
    [HideInInspector] public float currentScoreCounterNumber;

    [HideInInspector] public enum GameStates
    {
        intro, transition, failState, roundOne, roundTwo, roundThree, roundFour
    }

    [HideInInspector] public GameStates currentGameState;

    void Start()
    {
        currentGameState = GameStates.intro;

        OnGameStateSwitch();

        transitionNumber = 1;
    }

    void Update()
    {
        if (currentGameState == GameStates.roundFour)
        {
            currentScoreCounterNumber += 1 * Time.deltaTime;
            TextMeshProUGUI currentScoreText = currentScoreCounter.GetComponent<TextMeshProUGUI>();
            currentScoreText.text = "currentScore: " + Mathf.Round(currentScoreCounterNumber);

            if (currentScoreCounterNumber > highscoreCounterNumber)
            {
                highscoreCounterNumber = currentScoreCounterNumber;

                TextMeshProUGUI highscoreText = highScoreCounter.GetComponent<TextMeshProUGUI>();
                highscoreText.text = "High Score: " + Mathf.Round(highscoreCounterNumber);
            }
            
        }
    }

    public void OnGameStateSwitch()
    {       
        switch (currentGameState)
        {
            case GameStates.intro:
                //turn off the round controller
                RoundControllerGameObject.SetActive(false);
                playerUI.SetActive(false);

                //The games StartScreen
                introduction.SetActive(true);
                
                break;

            case GameStates.transition:
                //turn off the round controller
                RoundControllerGameObject.SetActive(false);
                playerUI.SetActive(false);

                
                if (transitionNumber == 1) //FIRST transtition introducing how to squish bugs
                {
                    //end the introduction
                    introduction.SetActive(false);

                    //set transition one to true
                    transitionOne.SetActive(true);

                    transitionNumber = 2;
                }
                else if (transitionNumber == 2) //SECOND transition introducing reparing keys
                {
                    //set transition one to true
                    transitionTwo.SetActive(true);

                    //turn off round controller
                    RoundControllerGameObject.SetActive(false);

                    transitionNumber = 3;
                }
                else if (transitionNumber == 3) //THIRD transition introducing armour bug
                {
                    //set transition one to true
                    transitionThree.SetActive(true);

                    //turn off round controller
                    RoundControllerGameObject.SetActive(false);

                    transitionNumber = 4;
                }
                else if (transitionNumber == 4) //transition from round 3 to 4. The infinite Round
                {
                    //set transition one to true
                    transitionFour.SetActive(true);

                    //turn off round controller
                    RoundControllerGameObject.SetActive(false);

                }

                break;

            case GameStates.failState:
                //turn off the round controller
                RoundControllerGameObject.SetActive(false);
                playerUI.SetActive(false);

                //What happends when you fail
                failState.SetActive(true);

                break;

            case GameStates.roundOne: //the games first round
                //turn ON the round controller
                RoundControllerGameObject.SetActive(true);
                playerUI.SetActive(true);

                //turn OFF transition one
                transitionOne.SetActive(false);

                RoundControllerOnRoundStart(); //triggers Round controller to check GameStates enum

                

                break;

            case GameStates.roundTwo: //the games Second round
                //turn ON the round controller
                RoundControllerGameObject.SetActive(true);
                playerUI.SetActive(true);

                //turn OFF transition two
                transitionTwo.SetActive(false);

                RoundControllerOnRoundStart(); //triggers Round controller to check GameStates enum

               
                break;

            case GameStates.roundThree: //the games Third round
                //turn ON the round controller
                RoundControllerGameObject.SetActive(true);
                playerUI.SetActive(true);

                //turn OFF transition Three
                transitionThree.SetActive(false);

                RoundControllerOnRoundStart(); //triggers Round controller to check GameStates enum
     

                break;

            case GameStates.roundFour: //the games Fourth round
                //turn ON the round controller
                RoundControllerGameObject.SetActive(true);
                playerUI.SetActive(true);

                //turn OFF transition Three
                transitionThree.SetActive(false);

                RoundControllerOnRoundStart(); //triggers Round controller to check GameStates enum


                break;
        }
    }

    void RoundControllerOnRoundStart()
    {
        RoundController roundControllerScript = RoundControllerGameObject.GetComponent<RoundController>();
        roundControllerScript.OnRoundStart();
        return;
    }

    public void GoToTransitionOne()
    {
        currentGameState = GameStates.transition;
        OnGameStateSwitch();
    }

    public void ToTutorialOne()
    {
        transitionOne.SetActive(false);
        tutorialOne.SetActive(true);
    }

    public void StartRoundOne()
    {
        //reset tutorial
        TutorialOne script = tutorialOne.GetComponent<TutorialOne>();
        script.buttonClicked = false;
        script.bugToDestroy.SetActive(true);

        tutorialOne.SetActive(false);
        currentGameState = GameStates.roundOne;

        OnGameStateSwitch();
    }

    public void ToTutorialTwo()
    {
        //turn off keyboard?
        inputScriptHolder.SetActive(false);

        transitionTwo.SetActive(false);
        tutorialTwo.SetActive(true);
    }

    public void StartRoundTwo()
    {
        //reset tutorial
        TutorialTwo script = tutorialTwo.GetComponent<TutorialTwo>();
        script.slider.value = 0;
        script.pressedKey.SetActive(true);

        //turn normal keybaord back on
        inputScriptHolder.SetActive(true);

        tutorialTwo.SetActive(false);
        currentGameState = GameStates.roundTwo;

        OnGameStateSwitch();
    }

    public void StartRoundThree()
    {
        transitionThree.SetActive(false);
        currentGameState = GameStates.roundThree;

        OnGameStateSwitch();
    }

    public void StartRoundFour()
    {
        transitionFour.SetActive(false);
        highScoreCounter.SetActive(true);
        currentScoreCounter.SetActive(true);
        currentGameState = GameStates.roundFour;

        OnGameStateSwitch();
    }

    public void ReturningFromFailState()
    {
        audioScript.PlayMusic(audioScript.attackOfTheLittleGuys);

        failState.SetActive(false);
        transitionNumber--;
        currentGameState = GameStates.transition;
        OnGameStateSwitch();
    }

    public void RestartingGame()
    {
        audioScript.PlayMusic(audioScript.attackOfTheLittleGuys);

        failState.SetActive(false);
        currentGameState = GameStates.intro;
        transitionNumber = 1;

        OnGameStateSwitch();
    }
}
