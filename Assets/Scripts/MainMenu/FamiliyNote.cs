using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class FamiliyNote : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] 
    TextMeshProUGUI Pressandhold;
    
    [SerializeField]
    Image Circle;

    [SerializeField]
    GameObject Note;

    bool buttonPressed;
    float buttonPressTime;
    float buttonTotalPressTime=2f;
    
    public void OnPointerDown(PointerEventData eventData)
    {
        buttonPressed = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        buttonPressed = false;
    }

    void Update()
    {
        if (buttonPressed)
        {
           Pressandhold.gameObject.SetActive(true);  
           buttonPressTime += Time.deltaTime;

           if (buttonPressTime >= buttonTotalPressTime)
           {
               buttonPressed = false;
               Pressandhold.gameObject.SetActive(false);  
               Note.gameObject.SetActive(true);  

           }
           
           Circle.fillAmount = buttonPressTime / buttonTotalPressTime;
        }

        if (!buttonPressed)
        {
            buttonPressTime -= Time.deltaTime;
            if (buttonPressTime <= 0)
            {
                buttonPressTime = 0;
            }
            Pressandhold.gameObject.SetActive(false);  
            Circle.fillAmount = buttonPressTime / buttonTotalPressTime;
        } 
    }

    public void ExitNotes()
    {
        buttonPressTime = 0;
        buttonPressed = false;
        Note.SetActive(false);
    }
}
