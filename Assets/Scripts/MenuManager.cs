using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    // public GameObject start;
    public GameObject introduce, teamInfo;
    // public GameObject exit;
    // public GameObject instr;

    private void Start()
    {
        introduce.SetActive(false);
        teamInfo.SetActive(false);
    }

    public void LoadingGame()
    {
        SceneManager.LoadScene(1);
    }

    public void EndingGame()
    {

        Application.Quit();
    }

    public void ShowHint()
    {
        introduce.SetActive(true);
    }

    public void HideHint()
    {
        introduce.SetActive(false);
    }

    public void ShowTeam()
    {
        teamInfo.SetActive(true);
    }

    public void HideTeam()
    {
        teamInfo.SetActive(false);
    }
}
