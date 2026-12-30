using UnityEngine;

public class GameState : MonoBehaviour
{
    [Header("GameObject Scripts are attatched to")]
    public GameObject RoundControllerGameObject;

    [Header("GameObjects that will become visible at the designated time")]
    public GameObject playerUI;
    public GameObject introduction;
    public GameObject transitionOne;
    public GameObject transitionTwo;
    public GameObject transitionThree;

    int transitionNumber;

    int introductionNumber;

    [HideInInspector] public enum GameStates
    {
        intro, transition, failState, roundOne, roundTwo, roundThree
    }

    [HideInInspector] public GameStates currentGameState;

    void Start()
    {
        currentGameState = GameStates.intro;

        OnGameStateSwitch();

        introductionNumber = 0;
        transitionNumber = 0;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnGameStateSwitch()
    {       
        switch (currentGameState)
        {
            case GameStates.intro:
                //turn off the round controller
                RoundControllerGameObject.SetActive(false);
                playerUI.SetActive(false);
                introductionNumber++;

                if (introductionNumber == 1)
                {
                    //The games StartScreen
                    introduction.SetActive(true);
                }
                else if (introductionNumber == 2)
                {
                    //this will be a tutorial how to play

                    
                }
                break;

            case GameStates.transition:
                //turn off the round controller
                RoundControllerGameObject.SetActive(false);
                playerUI.SetActive(false);

                //Transitional phases
                transitionNumber++;
                if (transitionNumber == 1) //FIRST transtition
                {
                    //end the introduction
                    introduction.SetActive(false);

                    //set transition one to true
                    transitionOne.SetActive(true);

                }
                else if (transitionNumber == 2) //SECOND transition
                {
                    //set transition one to true
                    transitionTwo.SetActive(true);

                    //turn off round controller
                    RoundControllerGameObject.SetActive(false);
                }
                else if (transitionNumber == 3) //THIRD transition
                {
                    //set transition one to true
                    transitionThree.SetActive(true);

                    //turn off round controller
                    RoundControllerGameObject.SetActive(false);
                }

                    break;

            case GameStates.failState:
                //turn off the round controller
                RoundControllerGameObject.SetActive(false);
                playerUI.SetActive(false ); 

                //What happends when you fail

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

    public void StartRoundOne()
    {
        currentGameState = GameStates.roundOne;

        OnGameStateSwitch();
    }

    public void StartRoundTwo()
    {
        currentGameState = GameStates.roundTwo;

        OnGameStateSwitch();
    }

    public void StartRoundThree()
    {
        currentGameState = GameStates.roundThree;

        OnGameStateSwitch();
    }
}
