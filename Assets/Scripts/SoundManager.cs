using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static AudioSource audioSrc;
    public static AudioClip roomBgm;
    public static AudioClip switchRoom;
    public static AudioClip dreamAppear;
    public static AudioClip loseYawn;
    public static AudioClip lose;
    //public static AudioClip catNormal;
    //public static AudioClip catCatched;
    public static AudioClip flyDie;
    public static AudioClip dreamErase;
    public static AudioClip menuBgm;
    public static AudioClip click;
    //public static AudioClip fly;
    public static AudioClip win;

    void Start()
    {
        audioSrc = GetComponent<AudioSource>();
        switchRoom = Resources.Load<AudioClip>("切换房间的声音");
        dreamAppear = Resources.Load<AudioClip>("噩梦气泡出现的声音");
        loseYawn = Resources.Load<AudioClip>("失败_打哈欠");
        lose = Resources.Load<AudioClip>("失败的声音");
        //catNormal = Resources.Load<AudioClip>("平常猫猫叫");
        //catCatched = Resources.Load<AudioClip>("抱猫的喵喵叫");
        flyDie = Resources.Load<AudioClip>("拍死苍蝇");
        dreamErase = Resources.Load<AudioClip>("擦掉噩梦气泡的声音");
        menuBgm = Resources.Load<AudioClip>("标题的BGM");
        click = Resources.Load<AudioClip>("点击按钮的声音");
        //fly = Resources.Load<AudioClip>("苍蝇飞");
        win = Resources.Load<AudioClip>("通关的声音");
    }
    public static void playSwitchRoom()
    {
        audioSrc.PlayOneShot(switchRoom);
    }
    public static void playDreamAppear()
    {
        audioSrc.PlayOneShot(dreamAppear);
    }
    public static void playLoseYawn()
    {
        audioSrc.PlayOneShot(loseYawn);
    }
    public static void playLose()
    {
        audioSrc.PlayOneShot(lose);
    }
   /* public static void playCatNormal()
    {
        audioSrc.PlayOneShot(catNormal);
        print("小猫正常叫");
    }
    public static void playCatCatched()
    {
        audioSrc.PlayOneShot(catCatched);
        print("小猫被抱起");
    }*/
    public static void playFlyDie()
    {
        audioSrc.PlayOneShot(flyDie);
    }
    public static void playDreamErase()
    {
        audioSrc.PlayOneShot(dreamErase);
    }
    public static void playMenuBgm()
    {
        audioSrc.PlayOneShot(menuBgm);
    }
    public static void playClick()
    {
        audioSrc.PlayOneShot(click);
    }
    /*public static void playFly()
    {
        audioSrc.PlayOneShot(fly);
    }*/
    public static void playWin()
    {
        audioSrc.PlayOneShot(win);
    }

}
