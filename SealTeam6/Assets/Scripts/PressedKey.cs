using System.Diagnostics;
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
    BoxCollider2D colider;  //BUG CHECKER

    [Header("Transparency Variable")]
    [SerializeField] private LayerMask enemyLayer;


    //Booleans
    private bool bugsChecked = false;

    public bool canBeDestroyed;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //GET THAT STUFF
        sprite = GetComponent<SpriteRenderer>();        //Got dat shit
        colider = GetComponent<BoxCollider2D>();        //Got dat shit
        colider.isTrigger = true;                       //Make sure it can trigger
        colider.enabled = false;                        //disabled until fully down

        timer = fallingTime + pauseTime + retractTime;  //Timer set to total of times
        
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

        //falling key cannot be destroyed yet
        canBeDestroyed = false;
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
                                                                        { colider.enabled = true; BugCheck(); bugsChecked = true; }
                    

                    //then nothing will happen
                        
                }
            }
            else
            {
                if(bugsChecked)
                                                                               { colider.enabled = false; bugsChecked = false; }
                                                                        //retract "animation"
                sizeCurrent += scalingUpTime * Time.deltaTime;
                color.a -= transparencyOut * Time.deltaTime;
            }
        }
        else
        {
            //TIMER IS LESS THAN 0, DESTROY
            //will destroy in indKeyScript. this calls out when it is done
            canBeDestroyed = true;
            Destroy(gameObject);
        }

        sprite.color = color;
        transform.localScale = new Vector3(sizeCurrent, sizeCurrent, sizeCurrent);
    }

    //private void OnCollisionStay2D(Collision2D collision)
    //{
    //    if (!collision.gameObject.CompareTag(targetTag)) return;         //colliding with anything beside an enemy returns nothing
    //    UnityEngine.Debug.Log("I couldn't destroy you...");

    //    if (!collision.gameObject.CompareTag(null)) return;         //colliding with anything beside an enemy returns nothing
    //    UnityEngine.Debug.Log("Nothing there.");

    //    Destroy(collision.gameObject);                        //colliding destroys the enemy
    //    UnityEngine.Debug.Log("I want to destroy you!");

    //}

    void BugCheck()
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(colider.transform.position, colider.size, 0f, enemyLayer);
        //UnityEngine.Debug.Log("Found " + hits.Length + " bug(s)!");
        foreach (Collider2D hit in hits)
        {
            UnityEngine.Debug.Log(hit.gameObject.name);

            if (hit.gameObject.name == "BugPrefab(Clone)")
            {
                
                AntAI defaultAntAiScript = hit.GetComponent<AntAI>();
                defaultAntAiScript.OnSquish();
            }
            else if (hit.gameObject.name == "ArmourBugPrefab(Clone)")
            {
                ArmourAntAI armouredAntAiScript = hit.GetComponent<ArmourAntAI>();
                armouredAntAiScript.OnSquish();
            }
            
        }
    }
}
