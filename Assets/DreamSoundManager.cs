using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DreamSoundManager : MonoBehaviour
{
    public static AudioSource audioSrc;
    void Start()
    {
        audioSrc = GetComponent<AudioSource>();
    }

    public static void playDreamAppear()
    {
        audioSrc.Play();
    }

    public static void stopDreamAppear()
    {
        audioSrc.Stop();
    }
}
