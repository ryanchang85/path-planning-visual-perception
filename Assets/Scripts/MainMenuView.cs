using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuView : MonoBehaviour
{
    Button btn_Walk;
    Button btn_Rotate;

    void Awake()
    {
        btn_Rotate = transform.Find("btn_Rotate").GetComponent<Button>();
        btn_Walk = transform.Find("btn_Walk").GetComponent<Button>();
    }

    public void ShowView(Action rotate,Action walk)
    {
        rotate?.Invoke();
        gameObject.SetActive(true);
        btn_Rotate.onClick.RemoveAllListeners();
        btn_Walk.onClick.RemoveAllListeners();
        btn_Rotate.onClick.AddListener(()=>{
            rotate?.Invoke();
        });
        btn_Walk.onClick.AddListener(() => {
            walk?.Invoke();
        });
    }
}
