using System.Collections;
using UnityEngine;

public class TransitionCoroutineScript : MonoBehaviour
{
    public Sprite spriteOne;
    public Sprite spriteTwo;
    void Start()
    {
        StartCoroutine(Animation());
    }
    public IEnumerator Animation()
    {
        SpriteRenderer thisSR = GetComponent<SpriteRenderer>();
        thisSR.sprite = spriteOne;
        yield return new WaitForSeconds(0.5f);
        thisSR.sprite = spriteTwo;
        yield return new WaitForSeconds(0.5f);
        Destroy(gameObject);
    }
}
