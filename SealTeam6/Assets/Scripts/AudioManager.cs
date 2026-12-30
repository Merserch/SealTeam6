using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    [Header("=======AUDIO SOURCES========")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource SFXSource;
    [SerializeField] private AudioMixer audioMixer;





    private Coroutine musicRoutine;

    [Header("=======MUSIC========")]
    public AudioClip attackOfTheLittleGuys;
    public AudioClip theFateOfTheBoard;

    [Header("=======CLIPS========")]
    public AudioClip failOutro;

    [Header("=======SFX========")]
    [Range(0, 100)]
    public int screamChance;
    public List<AudioClip> screams;
    public List<AudioClip> crushes;
    public List<AudioClip> eatings;




    public static AudioManager Instance { get; private set; }

    private float musicVolume;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        musicVolume = musicSource.volume;
    }

    private void Start()
    {
        //// Hook up the listener via code (or do this in the Inspector's OnValueChanged event)
        //volumeSlider.onValueChanged.AddListener(SetVolume);

        //// Initialize mixer volume to match the slider's starting value
        //SetVolume(volumeSlider.value);

        PlayMusic(attackOfTheLittleGuys);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }



    //Anywhere you want to start music, that would be at the start of round and when fail state is reached, use...
    // PlayMusic(attackOfTheLittleGuys);    -------   Start (already in this script), when the fail state is reset
    // PlayMusic(theFateOfTheBoard);        -------   On failing, it will automagically play the additional outro once


    public void PlayMusic(AudioClip clip, float fadeTime = 0.3f)
    {
        if (musicSource.clip == clip)
            return;

        if (clip == theFateOfTheBoard)
            SFXSource.PlayOneShot(failOutro);   //automagic 

        if (musicRoutine != null)
            StopCoroutine(musicRoutine);
        musicRoutine = StartCoroutine(PlayMusicRoutine(clip, fadeTime));
    }

    private IEnumerator PlayMusicRoutine(AudioClip clip, float fadeTime)
    {
        yield return Fade(0, fadeTime);

        musicSource.clip = clip;
        musicSource.Play();

        yield return Fade(musicVolume, fadeTime);
    }

    private IEnumerator Fade(float target, float duration)
    {
        float start = musicSource.volume;
        float time = 0;

        while (time < duration)
        {
            time += Time.deltaTime;
            musicSource.volume = Mathf.Lerp(start, target, time / duration);
            yield return null;
        }
    }


    //private void Update()                                       //EVERYTHING IN UPDATE IS JUST FOR TESTING
    //{
    //    if (Keyboard.current.aKey.wasPressedThisFrame)
    //    {
    //        int check = Random.Range(0, 100);
    //        if (check <= screamChance)
    //        {
    //            Debug.Log("I rolled for a scream!");
    //            PlayScream();

    //        }
    //        else
    //        {
    //            Debug.Log("I rolled for a crush!");
    //            PlayCrush();
    //        }

    //    }

    //    if (Keyboard.current.sKey.wasPressedThisFrame)
    //    {
    //        if (musicSource.clip == attackOfTheLittleGuys)
    //        {
    //            PlayMusic(theFateOfTheBoard);
    //        }
    //        else
    //        {
    //            PlayMusic(attackOfTheLittleGuys);
    //        }
    //    }
    //    if (Keyboard.current.dKey.wasPressedThisFrame)
    //    {
    //        PlayFailure();
    //    }
    //}

    //=======SFX LIBRARY=========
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

    public void PlayFailure()
    {
        SFXSource.PlayOneShot(failOutro);
    }    
 
    

    //========= VOLUME CONTROL ======== 
    //    Used by the sliders in menu

    //public void UpdateMaster()
    //{
    //    // Convert linear slider value (0.0001 to 1) to logarithmic decibels (-80dB to 0dB)
    //    //float dB = Mathf.Log10(Mathf.Clamp(sliderValue, 0.0001f, 1f)) * 20f;
    //    //audioMixer.SetFloat(exposedParameterName, dB);
    //}
}
