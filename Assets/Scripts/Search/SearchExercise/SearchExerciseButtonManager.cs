using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SearchExerciseButtonManager : MonoBehaviour
{
    AudioSource audioSource;

    public bool True;
    SearchExerciseManager searchExerciseManager;
    
    AudioSource[] allSoundSources;


    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        searchExerciseManager = Object.FindObjectOfType<SearchExerciseManager>();
    }

    public void SesCikar()
    {
        if (audioSource && searchExerciseManager.butonaBasilsinmi)
        {
            StopAllSounds();
            audioSource.Play();
        }

        if (True && searchExerciseManager.butonaBasilsinmi)
        {
            StopAllSounds();
            audioSource.Play();
            searchExerciseManager.PanelMove();
        }
    }
    
    void StopAllSounds()
    {
        allSoundSources = FindObjectsOfType(typeof(AudioSource)) as AudioSource[];
        foreach (AudioSource  audio in allSoundSources)
        {
            audio.Stop();   
        }
    }
}
