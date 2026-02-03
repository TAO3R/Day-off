using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Dishcloth : MonoBehaviour
{
    [SerializeField] private LevelManager levelManagerScript;

    private RoomManager room;

    [Header("擦除相关")]

    [SerializeField] private bool isDragged;    // 是否按下鼠标左键
    public bool IsDragged
    {
        get { return this.isDragged; }
        set { this.isDragged = value; }
    }

    [SerializeField] private bool hasCollided;  // 是否与bubble发生过碰撞 
    public bool HasCollided
    {
        get { return this.hasCollided; }
        set { this.hasCollided = value; }
    }
    [SerializeField] private Bubble targetingBubble;    // 正在尝试擦除的梦境泡泡
    public Bubble TargetingBubble
    {
        get { return this.targetingBubble; }
        set { this.targetingBubble = value; }
    }

    [SerializeField] private Vector3 ragStartPos;   // 一次擦除的起始位置
    public Vector3 RagStartPos
    {
        get { return this.ragStartPos; }
        set { this.ragStartPos = value; }
    }

    [SerializeField] private float wipeDistance;    //  满足一次擦拭的距离
    [SerializeField] private float wipeDisplacement;    // 满足一次擦拭的位移
    [SerializeField] private float distanceWiped;   // 一次擦除的累计距离
    public float DistanceWiped
    {
        get { return this.distanceWiped; }
        set { this.distanceWiped = value; }
    }

    private Vector3 lastFramePos;   // 抹布上一帧的位置，用于记录距离
    public Vector3 LastFramePos
    {
        get { return this.lastFramePos; }
        set { this.lastFramePos = value; }
    }

    private void OnEnable()
    {
        Cursor.visible = false;
        room = GameObject.Find("Room A").GetComponent<RoomManager>();

        // 擦除相关
        wipeDistance = 2.25f;
        wipeDisplacement = 1.5f;

        isDragged = false;
        hasCollided = false;
        ragStartPos = transform.position;
        distanceWiped = 0f;
    }

    private void Update()
    {
        //道具跟随鼠标移动
        Vector3 pos = Camera.main.WorldToScreenPoint(transform.position);//将对象坐标换成屏幕坐标
        Vector3 mousePos = new Vector3(Input.mousePosition.x, Input.mousePosition.y, pos.z);//让鼠标的屏幕坐标与对象坐标一致
        transform.position = Camera.main.ScreenToWorldPoint(mousePos);//将正确的鼠标屏幕坐标换成世界坐标交给物体

        // 擦除相关
        if (IsDragged && hasCollided)
        {
            distanceWiped += Vector3.Distance(lastFramePos, transform.position);
            lastFramePos = transform.position;
        }

        if (distanceWiped > wipeDistance && Vector3.Distance(ragStartPos, transform.position) > wipeDisplacement)
        {
            Debug.Log("distance wiped = " + distanceWiped + ", wipe distance = " + wipeDistance);
            targetingBubble.Wiped();
            distanceWiped = 0f;
            ragStartPos = transform.position;
        }
    }


    private void OnTriggerStay2D(Collider2D collision)
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (collision.tag == "Bubble")
            {
                // collision.transform.GetComponent<Bubble>().Clear();

            }
            else if (collision.tag == "Cat")
            {
                collision.transform.GetComponent<Cat>().RoomManagerScript.ChangeNoise(8);
            }
        }
    }

    private void OnMouseDown()
    {
        isDragged = true;
    }

    private void OnMouseUp()
    {
        isDragged = false;
        hasCollided = false;
        distanceWiped = 0f;
    }

    /*private bool WhetherWithinBubble()
    {
        return (transform.position.x > -1.25 && transform.position.x < 1.35 && transform.position.y > -2.15 && transform.position.y < 2.25);
    }*/

    //切换房间的时候，传入房间号
    private void ChangeRoom(char roomNum)
    {
        room = GameObject.Find("room" + roomNum).GetComponent<RoomManager>();
    }

    private RoomManager GetRoom()
    {
        return levelManagerScript.LevelRooms[(int)levelManagerScript.CurrentRoom].GetComponent<RoomManager>();
    }
}
