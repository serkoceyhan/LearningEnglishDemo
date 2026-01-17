using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{

    [SerializeField] 
    GameObject Logo;

    void Start()
    {
        OpenLogo();
    }

    void OpenLogo()
    {
        Logo.GetComponent<CanvasGroup>().DOFade(1, 0.5f);
        Logo.GetComponent<RectTransform>().DOScale(1, 0.5f);
    }

    public void NextScene(string SceneName)
    {
        SceneManager.LoadScene(SceneName);
    }
}
