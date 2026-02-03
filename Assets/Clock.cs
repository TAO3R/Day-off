using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Clock : MonoBehaviour
{
    private GameObject hour;
    private GameObject minute;

    private float degreesPerHour = 0.5f;
    private float degreesPerMinute = 6;


    [Header("时间")]

    [Tooltip("时间")]
    [SerializeField] private float timer = 0;


    void Start()
    {
        hour = transform.Find("Hour").gameObject;
        minute = transform.Find("Minute").gameObject;
    }


    void Update()
    {
        timer += Time.deltaTime;

        /*Quaternion oldMinuteRotation = minute.transform.localRotation;
         oldMinuteRotation.z -=   degreesPerMinute*Time.deltaTime;
         minute.transform.localRotation = oldMinuteRotation;

         Quaternion oldHourRotation = hour.transform.localRotation;
         oldHourRotation.z -=  degreesPerHour*Time.deltaTime;
         hour.transform.localRotation = oldHourRotation;*/

        float zMinute = minute.transform.rotation.z;
        minute.transform.localRotation = Quaternion.Euler(0f, 0f, zMinute + timer * -degreesPerMinute);

        float zHour = hour.transform.rotation.z;
        hour.transform.localRotation = Quaternion.Euler(0f, 0f, zHour + timer * -degreesPerHour);



    }
}
