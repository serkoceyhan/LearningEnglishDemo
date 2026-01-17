using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SearchButtonManager : MonoBehaviour
{
    AudioSource audioSource;
    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void StartSound()
    {
        if (audioSource)
            audioSource.Play();
    }
}
