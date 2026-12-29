using System.Collections;
using UnityEngine;

public class DeadBugFadeOut : MonoBehaviour
{

    void Start()
    {
        StartCoroutine(FadeOut());
    }

    public IEnumerator FadeOut()
    {
        float t = 1;
        while (t >= 0)
        {
            SpriteRenderer deadBugSR = GetComponent<SpriteRenderer>();
            Color currentAlpha = deadBugSR.color;

            Color newAlpha = currentAlpha;

            newAlpha.a = t;

            deadBugSR.color = newAlpha;

            t -= Time.deltaTime * 0.3f;
            yield return null;
        }
        Destroy(gameObject);  
    }
}
