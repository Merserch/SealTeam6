using UnityEngine;

public class GameState : MonoBehaviour
{
    [Header("GameObject Scripts are attatched to")]
    public GameObject RoundControllerGameObject;

    [Header("GameObjects that will become visible at the designated time")]
    public GameObject introduction;
    public GameObject transitionOne;
    public GameObject transitionTwo;
    public GameObject transitionThree;

    int transitionNumber;

    [HideInInspector] public enum GameStates
    {
        intro, transition, failState, roundOne, roundTwo, roundThree
    }

    [HideInInspector] public GameStates currentGameState;

    void Start()
    {
        currentGameState = GameStates.intro;

        OnGameStateSwitch();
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

                //The games Intro
                introduction.SetActive(true);

                break;

            case GameStates.transition:
                //turn off the round controller
                RoundControllerGameObject.SetActive(false);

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

                }
                break;

            case GameStates.failState:
                //turn off the round controller
                RoundControllerGameObject.SetActive(false);
                

                //What happends when you fail

                break;

            case GameStates.roundOne:
                //turn ON the round controller
                RoundControllerGameObject.SetActive(true);

                

                RoundControllerOnRoundStart(); //triggers Round controller to check GameStates enum

                //the games first round

                break;

            case GameStates.roundTwo:
                //turn ON the round controller
                RoundControllerGameObject.SetActive(true);
                RoundControllerOnRoundStart(); //triggers Round controller to check GameStates enum

                //the games Second round

                break;

            case GameStates.roundThree:
                //turn ON the round controller
                RoundControllerGameObject.SetActive(true);
                RoundControllerOnRoundStart(); //triggers Round controller to check GameStates enum

                //the games Third round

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
}
