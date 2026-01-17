using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.SceneManagement;

public class SearchExerciseManager : MonoBehaviour
{
    int bolumSayisi;
    public bool butonaBasilsinmi;
    AudioClip clip;
    AudioSource[] allSoundSources;
    StarControlManager starControlManager;

    private void Awake()
    {
        starControlManager = Object.FindObjectOfType<StarControlManager>();
    }

    void Start()
    {
        butonaBasilsinmi = false;
        StartSound();
    }
    
    public void PanelMove()
    {
        if (bolumSayisi>=36)
        {
            return;
        }
        
        bolumSayisi++;
        starControlManager.YildiziParlat(bolumSayisi);
        this.gameObject.GetComponent<RectTransform>().DOLocalMoveX(this.gameObject.GetComponent<RectTransform>().localPosition.x-1280f, 0.5f);
        //StopAllSounds();
        StartSound();
    }

    void StartSound()
    {
         butonaBasilsinmi = false;
         Transform obje = this.gameObject.transform.GetChild(bolumSayisi);
         for (int i = 0; i < 3; i++)
         {
             if (!obje.GetChild(i).GetComponent<SearchExerciseButtonManager>().True)
             {
                 clip= obje.GetChild(i).GetComponent<AudioSource>().clip;
                 break;
             }
         }
         AudioSource.PlayClipAtPoint(clip,Camera.main.transform.position);
         Invoke("ButonaBasilabilir",clip.length);
    }

    void ButonaBasilabilir()
    {
        butonaBasilsinmi = true;
    }

    void StopAllSounds()
    {
        allSoundSources = FindObjectsOfType(typeof(AudioSource)) as AudioSource[];
        foreach (AudioSource  audio in allSoundSources)
        {
            audio.Stop();   
        }
    }

    public void RepeatSound()
    {
        StopAllSounds();
        StartSound();
    }

    public void BackMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
