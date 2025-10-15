using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShowOnlyInfoView : MonoBehaviour
{
    Text txt_Info;
    Button btn_Quit;

    void Awake()
    {
        txt_Info = transform.Find("Content/txt_Info").GetComponent<Text>();
        btn_Quit = transform.Find("Content/btn_Quit").GetComponent<Button>();
    }

    public void ShowView(string content, Action start = null, Action finish = null)
    {
        start?.Invoke();
        gameObject.SetActive(true);
        txt_Info.text = content;
        btn_Quit.onClick.RemoveAllListeners();
        btn_Quit.onClick.AddListener(() => {
            finish?.Invoke();
            HideView();
        });
    }

    public void HideView()
    {
        gameObject.SetActive(false);
    }
}
