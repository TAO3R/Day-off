using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static LevelManager;
[SerializeField] public enum rooms { W, A, S, D }
public class LevelManager : MonoBehaviour
{
    #region variables

    public static LevelManager _instance;

    [Header("猫相关")]

    /*[Tooltip("猫的预制件")]  // 好像没用了
    [SerializeField] private GameObject catPrefab;*/

    [Tooltip("一关的所有房间内内最多有几只猫")]
    [SerializeField] private int catNumberMax = 1;
    public int CatNumberMax
    {
        get { return this.catNumberMax; }
        set { this.catNumberMax = value; }
    }

    [Tooltip("当前关卡内猫咪总数")]
    [SerializeField] private int catNumber;
    public int CatNumber
    {
        get { return this.catNumber; }
        set { this.catNumber = value; }
    }

    [Tooltip("当前关卡解锁房间数,从1到3分别解锁A, W, D；这个现在还没用")]
    [SerializeField] [Range(1, 3)] private int numberOfRoom = 1;

    [Tooltip("当前关卡A房间内猫可能刷新的点位")]
    [SerializeField] private GameObject[] roomASpawns;

    [Tooltip("当前关卡W房间内猫可能刷新的点位")]
    [SerializeField] private GameObject[] roomWSpawns;

    [Tooltip("当前关卡D房间内猫可能刷新的点位")]
    [SerializeField] private GameObject[] roomDSpawns;

    [Tooltip("存了当前场景内所有猫可能刷新的点位的二维数组")]
    private GameObject[][] catSpawns;

    [Tooltip("猫刷新所需最短时间")]
    [SerializeField] [Range(0, 60)] private int catSpawnMinCd;
    [Tooltip("猫刷新所需最长时间")]
    [SerializeField] [Range(0, 60)] private int catSpawnMaxCd;
    [Tooltip("距离下一只猫刷新所剩时间")]
    [SerializeField] private float catSpawnCD;


    [Space(10)]


    [Header("工具相关")]

    [Tooltip("选择不同工具所对应的按键")]
    [SerializeField] private KeyCode[] toolKeyCode;

    [Tooltip("不同工具以字符串形式储存的名字")]
    [SerializeField] private string[] toolName = { "swatter", "hand", "rag" };
    
    [SerializeField] public enum tools { swatter, hand, rag}

    [Tooltip("当前选择的工具")]
    [SerializeField] private tools tool;
    public tools Tool
    {
        get { return this.tool; }
        set { this.tool = value; }
    }

    [Tooltip("三个工具未选中时的工具栏Sprite")]
    [SerializeField] private Sprite[] toolUsual;

    [Tooltip("三个工具被选中时的工具栏Sprite")]
    [SerializeField] private Sprite[] toolChosen;

    [Tooltip("三个工具栏UI")]
    [SerializeField] private Image[] inventory;

    [Tooltip("苍蝇拍")]
    [SerializeField] public GameObject swatter;

    [Tooltip("手")]
    [SerializeField] public GameObject hand;

    [Tooltip("抹布")]
    [SerializeField] public GameObject dishcloth;


    [Space(10)]


    [Header("关卡相关")]

    [SerializeField] private bool passed;
    [SerializeField] private bool failed;
    public bool Passed
    {
        get { return this.passed; }
        set { this.passed = value; }
    }
    public bool Failed
    {
        get { return this.failed; }
        set { this.failed = value; }
    }

    [SerializeField] private Sprite[] passWindows, failWindows;

    [Tooltip("阿姨不同状态的两个sprite")]
    [SerializeField] private Sprite[] auntSprites;

    [Tooltip("阿姨UI")]
    [SerializeField] private Image aunt;

    [Tooltip("当前关卡通关所需要坚持的总时间")]
    [SerializeField] private float levelCountdown = 60f;

    [Tooltip("当前关卡通过所需要坚持的剩余时间")]
    [SerializeField] private float countdown;

    [SerializeField] private TextMeshProUGUI countdownText;

    [SerializeField] private UIManager UIManagerScript;

    [SerializeField] private GameObject passPopWindow, failPopWindow;

    /*[Tooltip("获取当前关卡内所有房间的Reference")]  // 好像没用了
    [SerializeField] private GameObject[] rooms;*/


    [Space(10)]


    [Header("切镜相关")]

    [Tooltip("场景内摄像机")]
    [SerializeField] private Camera cam;

    [Tooltip("一次场景切换所需时间")]
    [SerializeField] private float camMoveDuration = 2f;

    [Tooltip("当前是否在切镜")]
    [SerializeField] private bool isMoving = false;
    public bool IsMoving
    {
        get { return this.isMoving; }
        set { this.isMoving = value; }
    }

    

    [Tooltip("当前所在的房间")]
    [SerializeField] private rooms currentRoom;
    public rooms CurrentRoom
    {
        get { return this.currentRoom; }
        set { this.currentRoom = value; }
    }

    [Tooltip("目标房间")]
    [SerializeField] private rooms targetRoom;

    [Tooltip("场景内所有房间的索引，顺序应为WASD")]
    [SerializeField] private Transform[] levelRooms;
    public Transform[] LevelRooms
    {
        get { return this.levelRooms; }
        set { this.levelRooms = value; }
    }


    #endregion

    #region MonoBehavoir Callbacks

    private void Awake()
    {
        _instance = this;
    }

    void Start()
    {
        // 关卡相关
        countdown = levelCountdown;
        passed = false;
        failed = false;

        // 猫相关
        if (catSpawnMaxCd < catSpawnMinCd) { catSpawnMaxCd = catSpawnMinCd; }

        catSpawns = new GameObject[3][];
        catSpawns[0] = roomASpawns;
        catSpawns[1] = roomDSpawns;
        catSpawns[2] = roomWSpawns;

        catNumber = 0;
        SetCatSpawnCD();

        // 工具相关
        UpdateInventoryUI();
    }

    void Update()
    {
        if (passed || failed) { return; }
        
        // 通关检测
        if (countdown <= 0)
        {
            PassLevel();
        }
        else
        {
            countdown -= Time.deltaTime;

            // 更新倒计时UI
            countdownText.text = countdown.ToString();
        }

        // 猫咪刷新检测
        if (catNumber < catNumberMax)
        {
            if (catSpawnCD < 0)
            {
                SpawnCat();
                catNumber++;
                SetCatSpawnCD();
            }
            else
            {
                catSpawnCD -= Time.deltaTime;
            }
        }

        // 工具选择检测
        if (Input.GetKeyDown(toolKeyCode[0]))
        {   // 选择苍蝇拍
            if (tool != tools.swatter)
            {
                SelectSwatter();
                //Music
                SoundManager.playClick();
            }
        }
        else if (Input.GetKeyDown(toolKeyCode[1]))
        {   // 选择手
            if (tool != tools.hand)
            {
                SelectHand();
                //Music
                SoundManager.playClick();
            }
        }
        else if (Input.GetKeyDown(toolKeyCode[2]))
        {   // 选择未定的工具
            if (tool != tools.rag)
            {
                SelectRag();
                //Music
                SoundManager.playClick();
            }
        }

        // 移动检测
        if (!isMoving)
        {
            if (Input.GetKeyDown(KeyCode.W))
            {
                rooms tempTarget = GetTargetRoom(KeyCode.W);

                if (!isSameRoom(tempTarget))
                {
                    StartCoroutine(MoveCam(tempTarget));
                }
            }
            else if (Input.GetKeyDown(KeyCode.A))
            {
                rooms tempTarget = GetTargetRoom(KeyCode.A);

                if (!isSameRoom(tempTarget))
                {
                    StartCoroutine(MoveCam(tempTarget));
                }
            }
            else if (Input.GetKeyDown(KeyCode.S))
            {
                rooms tempTarget = GetTargetRoom(KeyCode.S);

                if (!isSameRoom(tempTarget))
                {
                    StartCoroutine(MoveCam(tempTarget));
                }
            }
            else if (Input.GetKeyDown(KeyCode.D))
            {
                rooms tempTarget = GetTargetRoom(KeyCode.D);

                if (!isSameRoom(tempTarget))
                {
                    StartCoroutine(MoveCam(tempTarget));
                }
            }

            // 阿姨UI
            RoomManager tempRoomManagerScipt = levelRooms[(int)currentRoom].GetComponent<RoomManager>();
            if (tempRoomManagerScipt != null)
            {
                if (tempRoomManagerScipt.enabled)
                {
                    if (tempRoomManagerScipt.NoiseLevel / tempRoomManagerScipt.NoiseSlider.maxValue >= 0.5f)
                    {
                        aunt.sprite = auntSprites[1];
                        // aunt.SetNativeSize();
                    }
                    else
                    {
                        aunt.sprite = auntSprites[0];
                        // aunt.SetNativeSize();
                    }
                }
                else
                {
                    aunt.sprite = auntSprites[0];
                    // aunt.SetNativeSize();
                }
            }
            else
            {
                aunt.sprite = auntSprites[0];
                // aunt.SetNativeSize();
            }
        }

        /*if (Input.GetKeyDown(KeyCode.Space))
        {
            UIManagerScript.PauseOrStart();
        }*/
    } // End of Update()

    #endregion

    #region Methods

    private void SpawnCat()
    {
        int roomNumber = Random.Range(0, numberOfRoom);
        GameObject cat = catSpawns[roomNumber][Random.Range(0, catSpawns[roomNumber].Length)];
        if (cat.activeSelf)
        {
            print(cat.activeSelf);
            SpawnCat();
        }
        else
        {
            cat.SetActive(true);
        }
        cat.GetComponent<Cat>().LevelManagerScript = GetComponent<LevelManager>();
        // cat.GetComponent<Cat>().RoomManagerScript = rooms[roomNumber].GetComponent<RoomManager>();
    }

    private void SetCatSpawnCD()
    {
        catSpawnCD = Random.Range((float)catSpawnMinCd, (float)catSpawnMaxCd);
    }

    public string GetToolName(tools _tool)
    {
        return toolName[(int)_tool];
    }

    public void SelectSwatter() // 选拍子
    {
        // Logic
        tool = tools.swatter;

        // UI
        UpdateInventoryUI();

        // Cursor
        swatter.SetActive(true);
        hand.SetActive(false);
        dishcloth.SetActive(false);       
    }

    public void SelectHand()    // 选手
    {
        // Logic
        tool = tools.hand;

        // UI
        UpdateInventoryUI();

        // Cursor
        hand.SetActive(true);
        swatter.SetActive(false);
        dishcloth.SetActive(false);
    }

    public void SelectRag()     // 选抹布
    {
        // Logic
        tool = tools.rag;

        // UI
        UpdateInventoryUI();

        // Cursor
        dishcloth.SetActive(true);
        swatter.SetActive(false);
        hand.SetActive(false);
    }

    private void UpdateInventoryUI()
    {
        for (int i = 0; i < inventory.Length; i++)
        {
            inventory[i].sprite = toolUsual[i];
            inventory[i].SetNativeSize();
        }

        inventory[(int)tool].sprite = toolChosen[(int)tool];
        inventory[(int)tool].SetNativeSize();
    }

    public void MatchCursorWithTool()
    {
        if (tool == tools.swatter)
        {
            SelectSwatter();
        }
        else if (tool == tools.hand)
        {
            SelectHand();
        }
        else
        {
            SelectRag();
        }
        Cursor.visible = false;
    }

    public void HideAllTool()
    {
        swatter.SetActive(false);
        hand.SetActive(false);
        dishcloth.SetActive(false);
    }

    private rooms GetTargetRoom(KeyCode _dir)
    {
        switch (_dir)
        {
            case KeyCode.W:
                switch (currentRoom)
                {
                    case (rooms.W):
                        return rooms.W;
                    case (rooms.A):
                        return rooms.A;
                    case (rooms.S):
                        return rooms.W;
                    case (rooms.D):
                        return rooms.D;
                }
                break;
            case KeyCode.A:
                switch (currentRoom)
                {
                    case (rooms.W):
                        return rooms.W;
                    case (rooms.A):
                        return rooms.A;
                    case (rooms.S):
                        return rooms.A;
                    case (rooms.D):
                        return rooms.S;
                }
                break;
            case KeyCode.S:
                switch (currentRoom)
                {
                    case (rooms.W):
                        return rooms.S;
                    case (rooms.A):
                        return rooms.A;
                    case (rooms.S):
                        return rooms.S;
                    case (rooms.D):
                        return rooms.D;
                }
                break;
            case KeyCode.D:
                switch (currentRoom)
                {
                    case (rooms.W):
                        return rooms.W;
                    case (rooms.A):
                        return rooms.S;
                    case (rooms.S):
                        return rooms.D;
                    case (rooms.D):
                        return rooms.D;
                }
                break;
        }

        return currentRoom;
    }

    private bool isSameRoom(rooms _target)
    {
        return currentRoom == _target;
    }

    private IEnumerator MoveCam(rooms _target)
    {
        if ((_target == CurrentRoom) ||
            (numberOfRoom == 1 && (_target == rooms.W || _target == rooms.D)) ||
            (numberOfRoom == 2 && _target == rooms.W)) 
            { yield break; }

        SoundManager.playSwitchRoom();

        isMoving = true;
        float timeElapsed = 0f;
        Vector2 initPos = levelRooms[(int)currentRoom].position;
        Vector2 targetPos = levelRooms[(int)_target].position;

        while (timeElapsed < camMoveDuration)
        {
            float process = timeElapsed / camMoveDuration;
            float currentX = Mathf.Lerp(initPos.x, targetPos.x, process);
            float currentY = Mathf.Lerp(initPos.y, targetPos.y, process);

            cam.transform.position = new Vector3(currentX, currentY, cam.transform.position.z);

            timeElapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        cam.transform.position = new Vector3(targetPos.x, targetPos.y, cam.transform.position.z);
        isMoving = false;
        currentRoom = _target;
    }

    void PassLevel()
    {
        // Debug.Log("You passed this level!");
        Time.timeScale = 0;
        passed = true;
        Cursor.visible = true;
        passPopWindow.SetActive(true);
        passPopWindow.GetComponent<Image>().sprite = passWindows[numberOfRoom - 1];
        HideAllTool();
        aunt.sprite = auntSprites[0];
        SoundManager.playWin();

        if (PlayerPrefs.GetInt("maxLevel", 1) == PlayerPrefs.GetInt("nowLevel"))
        {
            int nowLevel = PlayerPrefs.GetInt("nowLevel");
            PlayerPrefs.SetInt("maxLevel", (nowLevel + 1));
        }
        DestoryAllRoomNoise();
    }

    public void DestoryAllRoomNoise()
    {
        foreach (Transform roomTransform in levelRooms)
        {
            roomTransform.gameObject.GetComponent<RoomManager>().OnDisableNoiseList();
        }
    }

    public void NextLevel()
    {
        Time.timeScale = 1;
        if (SceneManager.GetActiveScene().buildIndex == SceneManager.sceneCountInBuildSettings - 1)
        {
            PlayerPrefs.SetInt("nowLevel", PlayerPrefs.GetInt("nowLevel") + 1);
            SceneManager.LoadScene(0);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    public void LevelFail()
    {
        Debug.Log("You have failed the level!");
        SoundManager.playLose();
        Time.timeScale = 0;
        failed = true;
        int failedRoom = GetFailedRoom();
        Debug.Log("The falling room is " + failedRoom);
        // ReloadLevel();
        switch (currentRoom)
        {
            case rooms.W:
                switch (failedRoom)
                {
                    case (int)rooms.W:
                        StartCoroutine(CamMoveAfterFailure(rooms.W));
                        break;
                    case (int)rooms.A:
                        StartCoroutine(CamMoveAfterFailure(rooms.S, rooms.A));
                        break;
                    case (int)rooms.S:
                        StartCoroutine(CamMoveAfterFailure(rooms.S));
                        break;
                    case (int)rooms.D:
                        StartCoroutine(CamMoveAfterFailure(rooms.S, rooms.D));
                        break;
                }
                break;
            case rooms.A:
                switch (failedRoom)
                {
                    case (int)rooms.W:
                        StartCoroutine(CamMoveAfterFailure(rooms.S, rooms.W));
                        break;
                    case (int)rooms.A:
                        StartCoroutine(CamMoveAfterFailure(rooms.A));
                        break;
                    case (int)rooms.S:
                        StartCoroutine(CamMoveAfterFailure(rooms.S));
                        break;
                    case (int)rooms.D:
                        StartCoroutine(CamMoveAfterFailure(rooms.S, rooms.D));
                        break;
                }
                break;
            case rooms.S:
                switch (failedRoom)
                {
                    case (int)rooms.W:
                        StartCoroutine(CamMoveAfterFailure(rooms.W));
                        break;
                    case (int)rooms.A:
                        StartCoroutine(CamMoveAfterFailure(rooms.A));
                        break;
                    case (int)rooms.S:
                        StartCoroutine(CamMoveAfterFailure(rooms.S));
                        break;
                    case (int)rooms.D:
                        StartCoroutine(CamMoveAfterFailure(rooms.D));
                        break;
                }
                break;
            case rooms.D:
                switch (failedRoom)
                {
                    case (int)rooms.W:
                        StartCoroutine(CamMoveAfterFailure(rooms.S, rooms.W));
                        break;
                    case (int)rooms.A:
                        StartCoroutine(CamMoveAfterFailure(rooms.S, rooms.A));
                        break;
                    case (int)rooms.S:
                        StartCoroutine(CamMoveAfterFailure(rooms.S));
                        break;
                    case (int)rooms.D:
                        StartCoroutine(CamMoveAfterFailure(rooms.D));
                        break;
                }
                break;
        }
    }

    public int GetFailedRoom()
    {
        if (currentRoom != rooms.S)
        {
            if (levelRooms[(int)currentRoom].GetComponent<RoomManager>().NoiseLevel > levelRooms[(int)currentRoom].GetComponent<RoomManager>().NoiseSlider.maxValue)
            {
                return (int)currentRoom;
            }
        }

        int index = 0;
        RoomManager tempRoomScript = null;

        for (int i = 1; i < levelRooms.Length; i++)
        {
            tempRoomScript = levelRooms[i].GetComponent<RoomManager>();

            if (tempRoomScript != null)
            {
                if (tempRoomScript.enabled)
                {
                    if (tempRoomScript.NoiseLevel > levelRooms[index].GetComponent<RoomManager>().NoiseLevel)
                    {
                        index = i;
                    }
                }
            }
        }

        return index;
    }

    private IEnumerator WaitToMove()
    {
        while (isMoving)
        {
            yield return new WaitForEndOfFrame();
        }
    }

    private IEnumerator CamMoveAfterFailure(rooms _target)
    {
        yield return StartCoroutine(WaitToMove());
        yield return StartCoroutine(MoveCam(_target));

        yield return new WaitForSecondsRealtime(1f);

        Cursor.visible = true;
        failPopWindow.SetActive(true);
        failPopWindow.GetComponent<Image>().sprite = failWindows[numberOfRoom - 1];
        HideAllTool();
        DestoryAllRoomNoise();
        aunt.sprite = auntSprites[1];
    }

    private IEnumerator CamMoveAfterFailure(rooms _target1, rooms _target2)
    {
        yield return StartCoroutine(WaitToMove());
        yield return StartCoroutine(MoveCam(_target1));
        yield return StartCoroutine(MoveCam(_target2));

        yield return new WaitForSecondsRealtime(1f);

        Cursor.visible = true;
        failPopWindow.SetActive(true);
        failPopWindow.GetComponent<Image>().sprite = failWindows[numberOfRoom - 1];
        HideAllTool();
        aunt.sprite = auntSprites[1];
    }

    public void ReloadLevel()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    #endregion
}
