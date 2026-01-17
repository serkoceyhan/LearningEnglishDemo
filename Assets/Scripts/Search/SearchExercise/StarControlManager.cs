using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class StarControlManager : MonoBehaviour
{
    [SerializeField]
    GameObject doluStar1, doluStar2, doluStar3;
    
    [SerializeField]
    GameObject EffectStar1, EffectStar2, EffectStar3;

    public void YildiziParlat(int gelenDeger)
    {
        print(gelenDeger);
        if (gelenDeger < 12)
        {
            EffectStar1.GetComponent<RectTransform>().DOScale(1,.2f).SetEase(Ease.OutBack);
            doluStar1.GetComponent<Image>().fillAmount= gelenDeger / 12f;
        }
        else if (gelenDeger >= 12 && gelenDeger < 24)
        {
            EffectStar2.GetComponent<RectTransform>().DOScale(1,.2f).SetEase(Ease.OutBack);
            doluStar2.GetComponent<Image>().fillAmount= (gelenDeger-12) / 12f;

        }
        else if (gelenDeger >= 24 && gelenDeger < 36)
        {
            EffectStar3.GetComponent<RectTransform>().DOScale(1,.2f).SetEase(Ease.OutBack);
            doluStar3.GetComponent<Image>().fillAmount= (gelenDeger-24) / 12f;
        }
         Invoke("ParlakligiGider", 0.5f);
    }

    void ParlakligiGider()
    {
        EffectStar1.GetComponent<RectTransform>().DOScale(0, .2f);
        EffectStar2.GetComponent<RectTransform>().DOScale(0, .2f);
        EffectStar3.GetComponent<RectTransform>().DOScale(0, .2f);

    }
}
