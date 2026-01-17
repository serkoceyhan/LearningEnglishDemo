using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class SearchManager : MonoBehaviour
{
    [SerializeField]  
    GameObject FadeImg;

    AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        //FadeImg.GetComponent<CanvasGroup>().DOFade(0, 1f).OnComplete(StartSounds);
    }

    void StartSounds()
    {
        if (audioSource)
        {
            audioSource.Play();
        }
    }

    public void NextScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
