using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;


public class DiscoverButtonManager : MonoBehaviour
{
    [SerializeField]
    AudioSource audioSource;
    Transform wordsPanel;
    GameObject obje;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        wordsPanel = GameObject.Find("AllWords").transform;
    }

    public void StartSound()
    {
        if (audioSource!=null)
        {
            audioSource.Play();
            obje = this.gameObject;
            Invoke("EkrandaHarfiAc", 1f);
        }
    }

    void EkrandaHarfiAc()
    {
        for (int i = 0; i < wordsPanel.childCount; i++)
        {
            if (this.obje.name == wordsPanel.GetChild(i).gameObject.name)
            {
                obje.transform.parent.gameObject.SetActive(false);
                wordsPanel.GetChild(i).GetComponent<RectTransform>().DOScale(1, 0.4f).SetEase(Ease.OutBack);
                wordsPanel.GetChild(i).GetComponent<DiscoverWordManager>().TumDaireleriAc(); 
                break;
            }
        }
    }
    
}
