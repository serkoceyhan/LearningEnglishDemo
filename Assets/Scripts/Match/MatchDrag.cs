using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.EventSystems;

public class MatchDrag : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    CanvasGroup canvasGroup;
    RectTransform rectTransform;
    public bool yerlestimi;
    Vector3 startPosition;
    AudioSource audioSource;
    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
    }

    //sürüklemeye basladıgında olacak
    public void OnBeginDrag(PointerEventData eventData)
    {
        audioSource.Play();
        yerlestimi = false;
        startPosition = rectTransform.anchoredPosition;
        canvasGroup.alpha = .8f;
        canvasGroup.blocksRaycasts = false;
    }
    
    //sürükleme esnasında olacak
    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta;
    }
    
    //sürüklendikten sonra olacak
    public void OnEndDrag(PointerEventData eventData)
    {
        if (!yerlestimi)
        {
            rectTransform.DOAnchorPos(startPosition, .5f);
            canvasGroup.blocksRaycasts = true;
        }
        else
        {
            canvasGroup.blocksRaycasts = false;
            canvasGroup.alpha = 1;
        }
    }
    
}
