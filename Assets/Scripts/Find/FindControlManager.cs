using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FindControlManager : MonoBehaviour
{ 
    int bolumSayisi;
    AudioClip clip;
    int harfAdet;
    public bool butonaBasilsinmi;
    AudioSource[] allSoundSources;


    void Start()
    {
        StartCoroutine(OpenWordsRoutine());
    }

    IEnumerator OpenWordsRoutine()
    {
        GameObject obje =this.transform.GetChild(bolumSayisi).gameObject;
        StartSound(); 
        while (harfAdet<3)
        {
            obje.transform.GetChild(harfAdet).GetComponent<CanvasGroup>().DOFade(1,.1f);
            yield return new WaitForSeconds(.2f);
            harfAdet++;
        }
    }
    
    void StartSound()
    {
        butonaBasilsinmi = false;
        Transform obje = this.gameObject.transform.GetChild(bolumSayisi);
        clip = obje.GetComponent<AudioSource>().clip;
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
