using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] private LevelManager levelManagerScript;

    public void SelectSwatter()
    {
        levelManagerScript.SelectSwatter();
    }

    public void SelectHand()
    {
        levelManagerScript.SelectHand();
    }

    public void SelectRag()
    {
        levelManagerScript.SelectRag();
    }
}
