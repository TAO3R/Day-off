using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Swatter : MonoBehaviour
{
    [SerializeField] private LevelManager levelManagerScript;
    //A房间
    public GameObject deskCat;
    public GameObject basketCat;
    public GameObject bedACat;
    //A房间
    public GameObject cageCat;
    public GameObject toiletCat;
    public GameObject bedWCat;
    //A房间
    public GameObject shelfCat;
    public GameObject houseCat;
    public GameObject bedDCat;

    public GameObject flyDie;
    private GameObject effect;

    private RoomManager room;
    private void OnEnable()
    {
        Cursor.visible = false;
        room = GameObject.Find("Room A").GetComponent<RoomManager>();
    }

    private void Update()
    {
        //道具跟随鼠标移动
        Vector3 pos = Camera.main.WorldToScreenPoint(transform.position);//将对象坐标换成屏幕坐标
        Vector3 mousePos = new Vector3(Input.mousePosition.x, Input.mousePosition.y, pos.z);//让鼠标的屏幕坐标与对象坐标一致
        transform.position = Camera.main.ScreenToWorldPoint(mousePos);//将正确的鼠标屏幕坐标换成世界坐标交给物体

        /*if (cat != null && Input.GetMouseButtonUp(0))
        {
            print("动画销毁");
            Destroy(cat);
        }*/
    }

    
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (collision.tag == "Fly")
            {
                effect = Instantiate(flyDie, collision.transform.position, flyDie.transform.rotation);
                SoundManager.playFlyDie();
                collision.transform.GetComponent<Fly>().Clear();
            }
            else if(collision.tag == "Cat")
            {
                collision.transform.GetComponent<Cat>().RoomManagerScript.ChangeNoise(8);
               // SoundManager.playCatCatched();
                switch (collision.name)
                {
                    case "Desk":
                        effect = Instantiate(deskCat);
                        break;
                    case "Basket":
                        effect = Instantiate(basketCat);
                        break;
                    case "BedA":
                        effect = Instantiate(bedACat);
                        break;
                    case "Cage":
                        effect = Instantiate(cageCat);
                        break;
                    case "Toilet":
                        effect = Instantiate(toiletCat);
                        break;
                    case "BedW":
                        effect = Instantiate(bedWCat);
                        break;
                    case "Shelf":
                        effect = Instantiate(shelfCat);
                        break;
                    case "BedD":
                        effect = Instantiate(bedDCat);
                        break;
                    case "House":
                        effect = Instantiate(houseCat);
                        break;
                }
               
            }
            StartCoroutine("DestoryEffect", effect);
        }
       
    }
    //切换房间的时候，传入房间号
    private void ChangeRoom(char roomNum)
    {
        room = GameObject.Find("room" + roomNum).GetComponent<RoomManager>();
    }

    private RoomManager GetRoom()
    {
        return levelManagerScript.LevelRooms[(int)levelManagerScript.CurrentRoom].GetComponent<RoomManager>();
    }

    IEnumerator DestoryEffect(GameObject cat)
    {
        yield return new WaitForSeconds(0.3f);
        Destroy(cat);
    }
    private void OnDisable()
    {
        Destroy(effect);
    }
}
