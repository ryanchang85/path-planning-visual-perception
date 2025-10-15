using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class OutDoorController : MonoBehaviour
{
    [SerializeField] GameObject cameraRot;
    [SerializeField] GameObject player;
    [SerializeField] MainMenuView mainMenuView;
    [SerializeField] ShowOnlyVideoView showOnlyVideoView;
    [SerializeField] ShowOnlyInfoView showOnlyInfoView;

    void Start()
    {
        mainMenuView.ShowView(RotateView,WalkView);
        showOnlyVideoView.HideView();
        showOnlyInfoView.HideView();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
                if (IsPointerOverGameObject(Input.mousePosition))
                {
                    print("触碰到UI啦");
                    return;
                }

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            bool res = Physics.Raycast(ray, out hit);
            if (res == true)
            {
                 if (hit.collider.tag == "ShowOnlyVideo")
                {
                    ShowOnlyVideo(hit.collider.GetComponent<ClickItemInfos>());
                }
                else if (hit.collider.tag == "ShowOnlyInfo")
                {
                    ShowOnlyInfo(hit.collider.GetComponent<ClickItemInfos>());
                }
            }

        }
    }

    void ShowOnlyVideo(ClickItemInfos clickItemInfos)
    {
        showOnlyVideoView.ShowView(clickItemInfos.videoClip);
    }
    void ShowOnlyInfo(ClickItemInfos clickItemInfos)
    {
        showOnlyInfoView.ShowView(clickItemInfos.info);
    }

    private void WalkView()
    {
        player.SetActive(true);
        cameraRot.SetActive(false);
    }

    private void RotateView()
    {
        player.SetActive(false);
        cameraRot.SetActive(true);
    }

    private bool IsPointerOverGameObject(Vector2 mousePosition)
    {
        //创建一个点击事件
        PointerEventData eventData = new PointerEventData(EventSystem.current);
        eventData.position = mousePosition;
        List<RaycastResult> raycastResults = new List<RaycastResult>();
        //向点击位置发射一条射线，检测是否点击UI
        EventSystem.current.RaycastAll(eventData, raycastResults);
        if (raycastResults.Count > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
