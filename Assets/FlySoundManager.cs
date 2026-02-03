using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlySoundManager : MonoBehaviour
{
    public static AudioSource audioSrc;
    void Start()
    {
        audioSrc = GetComponent<AudioSource>();
    }

   public static void playFly()
    {
        audioSrc.Play();
    }

    public static void stopFly()
    {
        audioSrc.Stop();
    }
}
