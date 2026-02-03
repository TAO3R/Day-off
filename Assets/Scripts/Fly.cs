using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fly : MonoBehaviour
{
    private float length = 4;
    private float width = 8;

    private RoomManager room;
    private Rigidbody2D rig;
    private float timerNoise=0;
    private float timerFly=0;
    public float speed = 2.5f;
    private Vector3 dir;
    private float xx;
    private float yy;


    void Start()
    {
        room = transform.parent.GetComponent<RoomManager>();
        //rig =  transform. GetComponent<Rigidbody2D>();
        room.NoiseList.Add(this.gameObject);
    }


    void Update() {
        //增加烦躁值
        timerNoise+= Time.deltaTime;
        timerFly+= Time.deltaTime;
        if (timerNoise >= 1)
        {
            timerNoise = 0;
             room.ChangeNoise(2);
           
        }
        //飞行
        if (timerFly >= 0.5)
        {
            timerFly = 0;
            xx = Random.Range(-1f, 1.1f);
            yy = Random.Range(-1f, 1.1f);
        }     
        LimitFly();
        dir = new Vector3(xx, yy, 0);      
        transform.position += dir * speed * Time.deltaTime;
        /*Quaternion oldRotation = transform.rotation;
        oldRotation.z = Random.Range(-30, 30);
        transform.rotation = oldRotation;
        transform.position += transform.forward * speed * Time.deltaTime;*/
    }

    void LimitFly()
    {

        if (transform.position.x < -width + room.gameObject.transform.position.x)
        {
            xx = Random.Range(0, 1f);
        }
        if (transform.position.x > width + room.gameObject.transform.position.x)
        {
            xx = Random.Range(-1f, 0);
        }
        if (transform.position.y < -length+1.3f + room.gameObject.transform.position.y)
        {
            yy = Random.Range(0, 1f);
        }
        if (transform.position.y > length + room.gameObject.transform.position.y)
        {
            yy = Random.Range(-1f, 0);
        }
        //根据前进的方向翻转图片
        if (xx > 0)
        {
            transform.localScale = new Vector3(-1,1,1);
        }
        else
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
    }
    public void Clear()
    {
        room.NoiseList.Remove(this.gameObject);
        room.FlyNumberCur--;
        Destroy(this.gameObject);
    }
}
