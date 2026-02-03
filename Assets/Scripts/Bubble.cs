using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bubble : MonoBehaviour
{
    [Tooltip("噩梦所在房间的脚本")]
    [SerializeField] private RoomManager room;

    [Tooltip("噩梦所在房间的打呼噜标识")]
    [SerializeField] private GameObject zzz;

    [Tooltip("噩梦首次出现增加的烦躁值")]
    [SerializeField] private int bubbleDebutNoiseIncrement;

    [Tooltip("记录噩梦还有多久会增加一次烦躁值的计时器")]
    [SerializeField] private float timer = 0;

    [Tooltip("噩梦增加烦躁值的间隔")]
    [SerializeField] private int noiseRiseInterval;

    [Tooltip("噩梦单次增加烦躁值的量")]
    [SerializeField] private int noiseIncrement;

    [Tooltip("用于存放噩梦每种模糊度的Sprite的数组")]
    [SerializeField] private Sprite[] bubbleSprites;

    [Tooltip("记录还需要几次擦拭从而清除噩梦")]
    [SerializeField] private int wipesNeeded;
    public int WipesNeeded
    {
        get { return this.wipesNeeded; }
        set { this.wipesNeeded = value; }
    }

    public bool isPlaySound = false;

    private void OnEnable()
    {
        // zzz = transform.parent.transform.Find("zzz").gameObject;
        // room = transform.parent.GetComponent<RoomManager>();

        zzz.SetActive(false);

        // 噪声相关
        //room.NoiseList.Add(this.gameObject);
        room.ChangeNoise(bubbleDebutNoiseIncrement);

        // 噩梦相关
        GetComponent<SpriteRenderer>().sprite = bubbleSprites[0];
        wipesNeeded = bubbleSprites.Length;     // 3
    }

    private void Update()
    {
        // Debug.Log("This is the " +  name + " update message.");

        timer += Time.deltaTime;
        if (timer > noiseRiseInterval)
        {
            Debug.Log("The timer: " + timer + " of " + name + " is greater than noise Rise Interval: " + noiseRiseInterval);
            timer = 0;
            room.ChangeNoise(noiseIncrement);
        }
        PlayDreamSound();
    }

    private void PlayDreamSound()
    {
        string roomName = room.gameObject.name;
        string roomNum = roomName.Substring(roomName.Length - 1, 1);
        print(roomNum);
        if ((roomNum == "W" && rooms.W == LevelManager._instance.CurrentRoom) ||
            (roomNum == "S" && rooms.S == LevelManager._instance.CurrentRoom) ||
            (roomNum == "A" && rooms.A == LevelManager._instance.CurrentRoom) ||
            (roomNum == "D" && rooms.D == LevelManager._instance.CurrentRoom))
        {
            if (!isPlaySound)
            {
                DreamSoundManager.playDreamAppear();
                isPlaySound = true;
            }
        }
        else
        {
            DreamSoundManager.stopDreamAppear();
            isPlaySound = false;
        }
    }

    private void OnDisable()
    {
        DreamSoundManager.stopDreamAppear();
        isPlaySound = false;
        room.NoiseList.Remove(this.gameObject);
        zzz.SetActive(true);
    }

    public void Clear()
    {
        room.NoiseList.Remove(this.gameObject);
        this.gameObject.SetActive(false);
        zzz.SetActive(true);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Rag")
        {
            Dishcloth ragScript = collision.GetComponent<Dishcloth>();
            if (ragScript.IsDragged)
            {
                if (!ragScript.HasCollided)
                {
                    ragScript.RagStartPos = collision.transform.position;
                    ragScript.TargetingBubble = transform.GetComponent<Bubble>();
                    ragScript.HasCollided = true;
                    ragScript.DistanceWiped = 0f;
                    ragScript.LastFramePos = ragScript.RagStartPos;
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Rag")
        {
            Dishcloth ragScript = collision.GetComponent<Dishcloth>();
            ragScript.HasCollided = false;
            ragScript.TargetingBubble = null;
        }
    }

    public void Wiped()
    {
        Debug.Log(name + " being wiped!");

        wipesNeeded--;
        SoundManager.playDreamErase();
        if (wipesNeeded == 0)
        {
            this.gameObject.SetActive(false);
        }

        if (wipesNeeded > 0)
        {
            GetComponent<SpriteRenderer>().sprite = bubbleSprites[bubbleSprites.Length - wipesNeeded];
        }
    }
}
