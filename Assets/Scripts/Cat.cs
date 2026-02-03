using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cat : MonoBehaviour
{
    #region Variables

    [Header("索引相关")]

    [SerializeField] private LevelManager levelManagerScript;
    public LevelManager LevelManagerScript
    {
        get { return this.levelManagerScript; }
        set { this.levelManagerScript = value; }
    }

    [SerializeField] private RoomManager roomManagerScript;
    public RoomManager RoomManagerScript
    {
        get { return this.roomManagerScript; }
        set { this.roomManagerScript = value; }
    }



    [Header("吵闹值相关")]

    [Tooltip("每隔一段时间猫猫对所在房间所增加的吵闹值")]
    [SerializeField] private int noiseIncrement = 10;

    [Tooltip("猫猫为所在房间增加吵闹值的间隔")]
    [SerializeField] private float noiseRiseInterval = 1f;

    [Tooltip("用于记录还有多久猫猫将为所在房间增加吵闹值")]
    [SerializeField] private float noiseRiseCd;

    public bool isPlaySound = false;

    #endregion

    #region MonoBehavoir Callbacks

    private void Awake()
    {
        //gameObject.SetActive(false);
    }

    /*private void Start()
    {
       RoomManagerScript = transform.parent.GetComponent<RoomManager>();
       RoomManagerScript.noiseList.Add(this.gameObject);
    }*/

    private void Start()
    {
        CatSoundManager.playCatNormal();
    }

    private void OnEnable()
    {
        //RoomManagerScript.NoiseList.Add(this.gameObject);
        noiseRiseCd = noiseRiseInterval;
       
    }

    public void OnDisable()
    {
        levelManagerScript.CatNumber--;
        gameObject.SetActive(false);
        roomManagerScript.NoiseList.Remove(this.gameObject);
        CatSoundManager.stopCatNormal();
        isPlaySound = false;
    }


    void Update()
    {
        // 吵闹值相关
        if (noiseRiseCd <= 0)
        {
            roomManagerScript.NoiseLevel += noiseIncrement;
            noiseRiseCd = noiseRiseInterval;
        }
        else
        {
            noiseRiseCd -= Time.deltaTime;
        }
        PlayCatSound();
    }

    private void PlayCatSound()
    {
        string roomName = roomManagerScript.gameObject.name;
        string roomNum = roomName.Substring(roomName.Length - 1, 1);
        if ((roomNum == "W" && rooms.W == LevelManager._instance.CurrentRoom) ||
            (roomNum == "S" && rooms.S == LevelManager._instance.CurrentRoom) ||
            (roomNum == "A" && rooms.A == LevelManager._instance.CurrentRoom) ||
            (roomNum == "D" && rooms.D == LevelManager._instance.CurrentRoom))
        {
            if (!isPlaySound)
            {
                CatSoundManager.playCatNormal();
                isPlaySound = true;
            }
        }
        else
        {
            CatSoundManager.stopCatNormal();
            isPlaySound = false;
        }
    }

    private void OnMouseDown()
    {
        // 测试用
        Debug.Log(name + " clicked by a " + LevelManagerScript.GetToolName(LevelManagerScript.Tool));
        
        return;

        // 如果mouse当前为手 则

        // Else...

    }

    /*public void Clear()
    {
        roomManagerScript.noiseList.Remove(this.gameObject);
        Destroy(this.gameObject);
    }*/

    #endregion
}
