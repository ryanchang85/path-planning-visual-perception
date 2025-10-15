using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class ShowOnlyVideoView : MonoBehaviour
{
    GameObject videoContent;
    Button btn_CloseVideo;
    VideoPlayer videoPlayer;

    void Awake()
    {
        videoContent = transform.Find("VideoContent").gameObject;
        btn_CloseVideo = videoContent.transform.Find("btn_CloseVideo").GetComponent<Button>();
        videoPlayer = videoContent.transform.Find("VideoPlayer").GetComponent<VideoPlayer>();
    }

    public void ShowView( VideoClip videoClip, Action finish = null)
    {
        gameObject.SetActive(true);
        videoPlayer.clip = videoClip;
        btn_CloseVideo.onClick.RemoveAllListeners();
        btn_CloseVideo.onClick.AddListener(() => {
            finish?.Invoke();
            HideView();
        });
    }
    public void HideView()
    {
        gameObject.SetActive(false);
    }
}
