using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class RoomManager : MonoBehaviour
{
    [SerializeField] private LevelManager levelManagerScript;
    
    [Header("噪声相关")]

    [Tooltip("当前房间的噪声值")]
    [SerializeField] private float noiseLevel = 0f;
    public float NoiseLevel
    {
        get { return this.noiseLevel; }
        set { this.noiseLevel = value; }
    }

    [Tooltip("房间没有噪音源时每秒减少的噪声值")]
    [SerializeField] private int noiseDecrement;

    [Tooltip("表示吵闹值百分比的滑块组件")]
    [SerializeField] private Slider noiseSlider;
    public Slider NoiseSlider
    {
        get { return this.noiseSlider; }
        set { this.noiseSlider = value; }
    }

    [Tooltip("用于储存当前房间内会发出噪声的物体的数组")]
    private List<GameObject> noiseList;
    public List<GameObject> NoiseList
    {
        get { return this.noiseList; }
        set { this.noiseList = value; }
    }

    [Tooltip("用于储存当前房间在其他地方用于提示吵闹值的感叹号图标")]
    [SerializeField] private GameObject[] remind;


    [Space(10)]


    [Header("苍蝇相关")]

    [Tooltip("一个房间内苍蝇的数量上限")]
    [SerializeField] private int flyNumberMax = 5;

    [Tooltip("当前房间内苍蝇数量")]
    [SerializeField] private int flyNumberCur = 0;
    public int FlyNumberCur
    {
        get { return this.flyNumberCur; }
        set { this.flyNumberCur = value; }
    }

    private float timer = 0f;

    [Tooltip("每过多久时间就会进行一次是否生成苍蝇的判定")]
    [SerializeField] private float flySpawnInterval = 1f;

    [Tooltip("单次判定内苍蝇生成的概率，0为不可能，10为一定生成")]
    [SerializeField] [Range(0, 10)] private int flyBornProb = 2;

    [Tooltip("苍蝇的预制件")]
    [SerializeField] private GameObject flyPre;

    private float length=4;
    private float width=8;


    [Space(10)]


    [Header("噩梦相关")]

    [Tooltip("当前房间内的噩梦气泡游戏物体")]
    [SerializeField] private GameObject bubble;

    [Tooltip("当前房间内的打呼噜标识游戏物体")]
    [SerializeField] private GameObject zzz;

    [Tooltip("噩梦刷新所需最短时间")]
    [SerializeField] [Range(10, 20)] private int bubbleBornMinCd = 12;

    [Tooltip("噩梦刷新所需最长时间")]
    [SerializeField] [Range(15, 30)] private int bubbleBornMaxCd = 15;

    [Tooltip("噩梦刷新所剩时间")]
    [SerializeField] private float bubbleBornCd;

    // private Transform roomPos;


    void Start()
    {
        // 噪声相关
        noiseList = new List<GameObject>();
        noiseSlider = transform.Find("Room Canvas/NoiseSlider").GetComponent<Slider>();

        // 噩梦相关
        if (bubbleBornMaxCd < bubbleBornMinCd)
        {
            bubbleBornMaxCd = bubbleBornMinCd;
        }

        bubbleBornCd = Random.Range(bubbleBornMinCd, bubbleBornMaxCd);
    }

    void Update()
    {        
        if (levelManagerScript.Passed || levelManagerScript.Failed) { return; }

        // 烦躁值检测 / 失败判定
        if (noiseLevel > noiseSlider.maxValue)
        {
            levelManagerScript.LevelFail();
        }
        
        timer += Time.deltaTime;
        if (timer > flySpawnInterval)
        {
            timer = 0;
            //没有噪音的时候，烦躁值下降
            if (noiseLevel >= 0 && noiseList.Count == 0)
            {
                ChangeNoise(-noiseDecrement);
                if (noiseLevel < 0) { noiseLevel = 0; }
            }
            //随机生成蚊子
            int isBorn = Random.Range(0, 10);
            if (isBorn < flyBornProb)
            {
                if (flyNumberCur < flyNumberMax)
                {
                    BornFly();
                }
            }
            /*//随机生成气泡
            if (isBorn < 2)
            {
                BornBubble();
            }*/

            PlayFlySound();
        }
        noiseSlider.value = noiseLevel;
        
        // 噩梦相关
        if (!bubble.activeSelf)
        {
            if(bubbleBornCd < 0)
            {
                BornBubble();
            }
            else
            {
                bubbleBornCd -= Time.deltaTime;
            }
        }

    } // End of Update()


    //生成苍蝇
    void BornFly()
    {
        float x = Random.Range(-width + transform.position.x, width + transform.position.x);  // (-2.7, 4)
        float y = Random.Range(-length+1.3f + transform.position.y, length + transform.position.y);    // (-8, 8)
        Vector3 pos = new Vector3(x, y, 0);
        GameObject fly = Instantiate(flyPre, pos, flyPre.transform.rotation);
        fly.transform.parent = this.transform;
        flyNumberCur++;
    }

    void PlayFlySound()
    {
        if (flyNumberCur > 0)
        {
            FlySoundManager.playFly();
        }
        else
        {
            FlySoundManager.stopFly();
        }
    }

    //生成噩梦
    void BornBubble()
    {
        zzz.SetActive(false);
        bubble.SetActive(true);
        bubbleBornCd = Random.Range(bubbleBornMinCd, bubbleBornMaxCd);
    }

    //改变烦躁值
    public void ChangeNoise(float noise)
    {
        noiseLevel += noise;
        Debug.Log(name + " has a noise level change of quantity: " + noise);
        
        if (this.noiseLevel / noiseSlider.maxValue >= 0.5f)
        {
            for (int i = 0; i < remind.Length; i++)
            {
                remind[i].gameObject.SetActive(true);
            }
            iTween.ShakePosition(noiseSlider.gameObject, new Vector3(0.3f, 0.3f, 0.3f), 0.3f);
            //.gameObject
        }
        else
        {
            for (int i = 0; i < remind.Length; i++)
            {
                remind[i].gameObject.SetActive(false);
            }
        }
        
    }

    public void OnDisableNoiseList()
    {
        foreach(GameObject noise in noiseList)
        {
            noise.SetActive(false);
        }
    }
    public void OnEnableNoiseList()
    {
        foreach (GameObject noise in noiseList)
        {
            noise.SetActive(true);
        }
    }
}
