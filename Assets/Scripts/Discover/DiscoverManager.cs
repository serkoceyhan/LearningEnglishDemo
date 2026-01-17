using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class DiscoverManager : MonoBehaviour
{
    [SerializeField]  
    GameObject wordPrefab;
    
    [SerializeField]
    Transform wordHolder;
    
    [SerializeField]
    AudioClip[] wordSounds;

    private string[] words = { "a", "b", "c", "d", "e", "f", "g" };
    int harfSayisi;

    private void Start()
    {
        HarfleriSirala();
    }

    void HarfleriSirala()
    {
        for (int i = 0; i < words.Length; i++)
        {
            GameObject harfObje=Instantiate(wordPrefab, wordPrefab.transform.position, Quaternion.identity);
            harfObje.transform.GetChild(0).GetComponent<TMP_Text>().text = words[i];
            harfObje.name = words[i];
            harfObje.transform.SetParent(wordHolder);
            wordHolder.localPosition = new Vector3(470, 0, 0);
        }

        StartCoroutine(ShowWordsRoutine());
    }

    IEnumerator ShowWordsRoutine()
    {
        while (harfSayisi < words.Length)
        {
            wordHolder.GetChild(harfSayisi).GetComponent<CanvasGroup>().DOFade(1, 0.5f);
            wordHolder.GetChild(harfSayisi).GetComponent<RectTransform>().DOScale(1, 0.5f).SetEase(Ease.OutBack);
            wordHolder.GetChild(harfSayisi).GetComponent<AudioSource>().clip = wordSounds[harfSayisi];
            
            yield return new WaitForSeconds(0.2f);
            harfSayisi++;
        }
    }
    
}
