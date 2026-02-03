using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeCursor : MonoBehaviour
{
    public Texture2D swatter;
    public Texture2D hand;
    public Texture2D dishcloth;
    public GameObject go;

    public void ChangeToSwatter()
    {
        Cursor.SetCursor(swatter, new Vector2(0, 0),CursorMode.Auto);
    }

    public void ChangeToHand()
    {
        Cursor.SetCursor(hand, new Vector2(0, 0), CursorMode.Auto);
    }

    public void ChangeToDishcloth()
    {
        Cursor.SetCursor(dishcloth, new Vector2(0, 0), CursorMode.Auto);
    }
    private void Update()
    {
        Cursor.visible = false;
        go.GetComponent<RectTransform>().position = new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0);
    }
    public void Change()
    {
       
    }
}
