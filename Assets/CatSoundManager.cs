using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatSoundManager : MonoBehaviour
{
    public static AudioSource audioSrc;
    public static AudioClip catNormal;
    public static AudioClip catCatched;
    void Start()
    {
        audioSrc = GetComponent<AudioSource>();
        catNormal = Resources.Load<AudioClip>("Ζ½³£Γ¨Γ¨½Π");
        catCatched = Resources.Load<AudioClip>("±§Γ¨µΔίχίχ½Π");
    }

    public static void playCatNormal()
    {
        audioSrc.Play();
    }
    public static void stopCatNormal()
    {
        audioSrc.Stop();
    }
    public static void playCatCatched()
    {
        audioSrc.PlayOneShot(catCatched);
    }


}
