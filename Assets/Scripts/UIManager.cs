using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Sprite pauseSprite;
    public Sprite startSprite;
    private Button button;
    private bool isPause = false;

    [SerializeField] private GameObject hint, story;

    private void Start()
    {
        button = transform.GetComponent<Button>();
        // sound = GameObject.Find("Sound").gameObject;

        hint.SetActive(false);

        if (SceneManager.GetActiveScene().buildIndex == 2)
        {
            Time.timeScale = 0;
            LevelManager._instance.HideAllTool();
            Cursor.visible = true;
            Debug.Log("log message.");
        }
        else
        {
            LevelManager._instance.MatchCursorWithTool();
        }
    }
    private void Update()
    {
        if (EventSystem.current.IsPointerOverGameObject())
        {
            Cursor.visible = true;
            LevelManager._instance.HideAllTool();
        }
        else if(Cursor.visible)
        {
            Cursor.visible = false;
            LevelManager._instance.MatchCursorWithTool();
        }
    }
    public void PauseOrStart()
    {
        if (!isPause)
        {

            isPause = true;
            Cursor.visible = true;
            button.image.sprite = startSprite;
            Time.timeScale = 0f;
            ShowHint();
        }
        else
        {

            isPause = false;
            Cursor.visible = false;
            button.image.sprite = pauseSprite;
            Time.timeScale = 1f;
            HideHint();
        }
    }

    public void Again()
    {
        Cursor.visible = true;
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Home()
    {
        Cursor.visible = true;
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }

    public void ShowHint()
    {
        hint.SetActive(true);
        LevelManager._instance.HideAllTool();
    }

    public void HideHint()
    {
        hint.SetActive(false);
        LevelManager._instance.MatchCursorWithTool();
    }

    public void HideStory()
    {
        story.SetActive(false);
        Time.timeScale = 1;
        LevelManager._instance.MatchCursorWithTool();
    }
}
