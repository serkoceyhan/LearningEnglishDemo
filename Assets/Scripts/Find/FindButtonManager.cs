using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FindButtonManager : MonoBehaviour
{ 
    AudioSource audioSource;
    public bool True;
    AudioSource[] allSoundSources;
    FindControlManager findControlManager;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        findControlManager = Object.FindObjectOfType<FindControlManager>();
    }
    public void SesCikar()
    {
        if (audioSource && findControlManager.butonaBasilsinmi)
        {
            StopAllSounds();
            audioSource.Play();
        }

        if (audioSource && findControlManager.butonaBasilsinmi)
        {
            StopAllSounds();
            audioSource.Play();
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
