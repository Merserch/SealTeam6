using UnityEngine;



public class PressedKey : MonoBehaviour
{
    Animator bugAnimator;

    private int fadingInHash, fadingOutHash;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bugAnimator = GetComponent<Animator>();
        fadingInHash = Animator.StringToHash("IsFadingIn");
        fadingOutHash = Animator.StringToHash("IsFadingOut");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
