using System.Collections;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class ArmourAntAI : MonoBehaviour
{
    public float baseSpeed;

    public float minTimeUntilAttack;
    public float maxTimeUntilAttack;
    [HideInInspector] public float timeUntilAttack;
    [HideInInspector] public float timeSinceSpawnIn;

    private enum bugState { walking, idle }
    private bugState currentBugState;

    private Vector2 moveToPoint;

    public float idleTime;

    public GameObject injuredArmourBugPrefab;
    public GameObject squishArmourBugPrefab;
    public GameObject deadSprite;

    [HideInInspector] public int armourBugLife = 2;

    public AudioManager audioScript;
    public InputTracker inputScript;
    public RoundController roundControllerScript;

    void Start()
    {
        currentBugState = bugState.walking;
        OnBugStateSwitch();

        timeUntilAttack = Random.Range(minTimeUntilAttack, maxTimeUntilAttack);
        timeSinceSpawnIn = 0;
    }

    // Update is called once per frame
    void Update()
    {

        if (Vector2.Distance(transform.position, moveToPoint) < 0.1 && currentBugState == bugState.walking)
        {
            //Debug.Log("bug has reached destination");
            //idle for a bit then switch back to walking
            currentBugState = bugState.idle;
            OnBugStateSwitch();
        }
        else
        {
            //sending out a raycast from the bugs position to the move to point
            Vector2 RayDirection = moveToPoint - (Vector2)transform.position;
            float dist = Vector2.Distance(transform.position, moveToPoint);
            RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, RayDirection, dist);

            Debug.DrawRay(transform.position, RayDirection);

            foreach (RaycastHit2D hit in hits)
            {
                if (hit.collider.CompareTag("HurtsBugs"))
                {
                    moveToPoint = transform.position;
                    return;
                }
            }

            Vector2 direction = (Vector3)moveToPoint - transform.position;
            transform.up = direction;
            direction.Normalize();
            transform.position += (Vector3)direction * baseSpeed * Time.deltaTime;


        }

        //ATTACKING
        timeSinceSpawnIn += 1 * Time.deltaTime;
        if (timeSinceSpawnIn > timeUntilAttack)
        {
            //do attack
            Attack();
            timeSinceSpawnIn = 0;
        }

    }

    private void OnBugStateSwitch()
    {
        //get a random point within a square, if the point is within the bounds of an eragular shape i will make, do it, if not, pick a new spot
        switch (currentBugState)
        {
            case bugState.walking:
                //select where it will move to
                moveToPoint = ChooseRandomPoint(moveToPoint);
                //Debug.Log("bug is walking");
                break;
            case bugState.idle:
                //wait a few seconds
                //Debug.Log("bug is idle");
                StartCoroutine(pauseMovment());
                break;

        }
    }


    public void OnSquish()
    {
        Debug.Log("armour bug squished");

        //do something
        armourBugLife--;
        SpriteRenderer armourSR = GetComponent<SpriteRenderer>();

        if (armourBugLife == 1)
        {
            //instantiate injured bug
            GameObject spawningInjuredBug = Instantiate(injuredArmourBugPrefab, transform.position, Quaternion.identity);
            ArmourAntAI injuredBugAiScript = spawningInjuredBug.GetComponent<ArmourAntAI>();
            roundControllerScript.bugs.Add(spawningInjuredBug);
            injuredBugAiScript.baseSpeed = baseSpeed + 2;
            injuredBugAiScript.armourBugLife = 1;
            injuredBugAiScript.audioScript = audioScript;
            injuredBugAiScript.inputScript = inputScript;
            injuredBugAiScript.timeUntilAttack = timeUntilAttack;
            injuredBugAiScript.timeSinceSpawnIn = timeSinceSpawnIn;
            injuredBugAiScript.roundControllerScript = roundControllerScript;

            //make them invinsible for a second or two
            injuredBugAiScript.StartCoroutine(injuredBugAiScript.invinsibleTimer());

            Destroy(gameObject);
        }
        if (armourBugLife == 0)
        {
            Instantiate(squishArmourBugPrefab, transform.position, Quaternion.identity);
            Instantiate(deadSprite, transform.position, Quaternion.identity);
            audioScript.SFXSquish();
            Destroy(gameObject);
        }

        Debug.Log("armour bug life = " + armourBugLife);

    }

    Vector2 ChooseRandomPoint(Vector2 moveToPoint)
    {
        int squareDetermined = Random.Range(0, 101);

        if (squareDetermined <= 25) //inside top row of keys
        {
            moveToPoint = new Vector2(Random.Range(-8.66f, 8.67f), Random.Range(0.99f, 2.55f)); //random ranges are the mins and max of the row (random range(minX, MaxX) random range(minY, maxY)
        }
        else if (squareDetermined > 25 && squareDetermined <= 50) //inside middle row
        {
            moveToPoint = new Vector2(Random.Range(-8.02f, 8.03f), Random.Range(-0.33f, 0.99f));
        }
        else if (squareDetermined > 51 && squareDetermined <= 75) //inside bottom row
        {
            moveToPoint = new Vector2(Random.Range(-7.2f, 7.45f), Random.Range(-1.79f, -0.35f));
        }
        else if (squareDetermined > 76 && squareDetermined <= 51) //inside space bar
        {
            moveToPoint = new Vector2(Random.Range(-4.37f, 4.3f), Random.Range(-3.03f, -1.81f));
        }

        return moveToPoint;

    }

    public IEnumerator pauseMovment()
    {
        //Debug.Log("idle timer started");
        yield return new WaitForSeconds(idleTime);

        //change state
        currentBugState = bugState.walking;
        OnBugStateSwitch();

        //debug for clearity
        //Debug.Log("idle timer ended");
        yield return null;
    }

    public IEnumerator invinsibleTimer()
    {
        Collider2D armourBugCollider = GetComponent<Collider2D>();
        armourBugCollider.enabled = false;
        yield return new WaitForSeconds(1);
        armourBugCollider.enabled = true;
    }

    public void Attack()
    {
        float closestKey = float.PositiveInfinity;
        int closestKeyIndex = inputScript.keys.Length + 1;


        //find closest key, injure it
        for (int i = 0; i < inputScript.keys.Length; i++)
        {
            IndKeysScript indexedKeyScript = inputScript.keys[i].GetComponent<IndKeysScript>();

            if (indexedKeyScript.keyState == IndKeysScript.indKeyState.healthy)
            {
                float thisKeysDistance = Vector2.Distance(transform.position, inputScript.keys[i].transform.position);
                if (thisKeysDistance < closestKey)
                {
                    closestKey = thisKeysDistance;
                    closestKeyIndex = i;
                }
            }
        }
        roundControllerScript.destroyedKeys++;

        audioScript.PlayEating();

        IndKeysScript keyToDestroyScript = inputScript.keys[closestKeyIndex].GetComponent<IndKeysScript>();
        keyToDestroyScript.keyState = IndKeysScript.indKeyState.injured;
        keyToDestroyScript.SpawnCrusher();
    }
}
