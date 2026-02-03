using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hand : MonoBehaviour
{
    [SerializeField] private LevelManager levelManagerScript;

    public GameObject catchCat;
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
    }


    private void OnTriggerStay2D(Collider2D collision)
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (collision.tag == "Cat")
            {
                collision.gameObject.SetActive(false);
                // collision.transform.GetComponent<Cat>().OnDisable();

                Vector3 pos = this.transform.position;
                pos.y += 0.5f;
                effect = Instantiate(catchCat,pos,catchCat.transform.rotation);
                iTween.ShakePosition(effect, new Vector3(0.5f, 0, 0), 0.5f);
                
                CatSoundManager.playCatCatched();
                StartCoroutine("DestoryEffect", effect);
                
            }
            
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

    IEnumerator DestoryEffect(GameObject effect)
    {
        yield return new WaitForSeconds(0.5f);
        Destroy(effect);
    }

    private void OnDisable()
    {
        Destroy(effect);
    }
}
