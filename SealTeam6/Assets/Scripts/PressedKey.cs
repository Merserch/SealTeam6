using UnityEngine;



public class PressedKey : MonoBehaviour
{
    [Header("Timing Variables")]  //TIME STUFF
    [Range(0f, 10f)]
    public float fallingTime;
    [Range(0f, 10f)]
    public float pauseTime;
    [Range(0f, 10f)]
    public float retractTime;
    private float timer;

    [Header("Size Variables")]  //SIZE STUFF
    [Tooltip("Unpressed should be larger than Pressed")]
    [Range(0f, 10f)]
    public float pressedSize;
    private Vector3 pressedSizeCoverted;
    [Range(0f, 10f)]
    public float unpressedSize;
    private Vector3 unpressedSizeCoverted;
    private float sizeCurrent;
    private float scalingUpTime;
    private float scalingDownTime;

    [Header("Transparency Variable")]  //TRANSPARENCY STUFF
    [Range(0f, 1f)]
    public float startingTransparency;
    private Color color;
    private float transparencyIn;
    private float transparencyOut;

    //GET THIS STUFF
    SpriteRenderer sprite;

    //Booleans
    private bool bugsChecked = false;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = fallingTime + pauseTime + retractTime;  //Timer set to total of times
        sprite = GetComponent<SpriteRenderer>();        //Got dat shit
        color = sprite.color;                           //set base colours 
        color.a = startingTransparency;                 //set the alpha to starting value
        sprite.color = color;                           //assign the colour to the sprite
        transparencyIn = (1f - startingTransparency) / fallingTime;
        transparencyOut = 1f / retractTime;             //multipliers for falling/rising
        

        pressedSizeCoverted = new Vector3(pressedSize, pressedSize, pressedSize);           //converting to V3
        unpressedSizeCoverted = new Vector3(unpressedSize, unpressedSize, unpressedSize);   //converting to V3

        sizeCurrent = unpressedSize;
        transform.localScale = new Vector3(sizeCurrent, sizeCurrent, sizeCurrent);          //set starting size
        scalingDownTime = (unpressedSize - pressedSize)/ fallingTime;                       //multiplier for falling
        scalingUpTime = (unpressedSize = pressedSize) / retractTime;                        //multiplier for rising
    }

    // Update is called once per frame
    void Update()
    {

        timer -= Time.deltaTime;

        if(timer >= 0)
        {
            if(timer > retractTime)
            {
                if(timer > pauseTime + retractTime)                     //   vvv THE TIMELINE vvv
                {
                                                                        //falling "animation"
                    sizeCurrent -= scalingDownTime * Time.deltaTime;
                    color.a += transparencyIn * Time.deltaTime;
                }
                else
                {
                                                                        //pause for this duration

                    //sure up the values to the correct size and fully opaque
                    if(transform.localScale != pressedSizeCoverted)
                    {transform.localScale = pressedSizeCoverted;}

                    if (sprite.color.a != 1f)
                    {color.a = 1f;}
                                                                        //after suring those up, check for bugs
                    if (!bugsChecked)
                                                                                { BugCheck(); bugsChecked = true; }

                    //then nothing will happen
                        
                }
            }
            else
            {
                                                                        //retract "animation"
                sizeCurrent += scalingUpTime * Time.deltaTime;
                color.a -= transparencyOut * Time.deltaTime;
            }
        }
        else
        {
                                                                        //TIMER IS LESS THAN 0, DESTROY

            Destroy(gameObject);
        }

        sprite.color = color;
        transform.localScale = new Vector3(sizeCurrent, sizeCurrent, sizeCurrent);
    }

    void BugCheck()
    {

    }
}
