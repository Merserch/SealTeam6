using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;

public class AudioManager : MonoBehaviour
{
    [Header("=======AUDIO SOURCES========")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource SFXSource;


    private Coroutine musicRoutine;

    [Header("=======MUSIC========")]
    public AudioClip attackOfTheLittleGuys;

    [Header("=======SFX========")]
    [Range(0, 100)]
    public int screamChance;
    public List<AudioClip> screams;
    public List<AudioClip> crushes;
    public List<AudioClip> eatings;




    public static AudioManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;

            //Instance = this;
        }
    }

    private void Start()
    {
        musicSource.clip = attackOfTheLittleGuys;
        musicSource.Play();

        Debug.Log("Playing " + musicSource.clip.name);
        Debug.Log("Volume is set to " + musicSource.volume);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void PlayMusic(AudioClip clip, float volume = 1f, float fadeTime = 0.5f)
    {
        if (musicSource.clip == clip)
            return;

        if (musicRoutine != null)
            StopCoroutine(musicRoutine);
        musicRoutine = StartCoroutine(PlayMusicRoutine(clip, volume, fadeTime));
    }

    private IEnumerator PlayMusicRoutine(AudioClip clip, float volume, float fadeTime)
    {
        musicSource.clip = clip;
        musicSource.Play();

        yield break;
    }

    public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }


    private void Update()
    {
        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            int check = Random.Range(0, 100);
            if (check <= screamChance)
            {
                Debug.Log("I rolled for a scream!");
                PlayScream();

            }
            else
            {
                Debug.Log("I rolled for a crush!");
                PlayCrush();
            }

        }

        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            Debug.Log("I'm biting the board!");
            PlayEating();
        }
    }

    public void SFXSquish()
    {
        int check = Random.Range(0, 100);
        if (check <= screamChance)
        {
            Debug.Log("I rolled for a scream!");
            PlayScream();

        }
        else
        {
            Debug.Log("I rolled for a crush!");
            PlayCrush();
        }
    }

    private void PlayCrush()
    {
        Debug.Log("Play a crush!");
        SFXSource.PlayOneShot(crushes[Random.Range(0, crushes.Count)]);
    }
    private void PlayScream()
    {
        Debug.Log("Play a scream!");
        SFXSource.PlayOneShot(screams[Random.Range(0, screams.Count)]);
    }

    public void PlayEating()
    {
        int index = Random.Range(0, eatings.Count);
        SFXSource.PlayOneShot(eatings[index]);
    }
}
