using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FirstCamera : MonoBehaviour
{
    public Transform cameraTsfm;
    public float mousespeed = 5f;
    //public Vector2 horizontalAngleRange = new Vector2(-45,45);
    public Vector2 verticalAngleRange = new Vector2(-45,45);
    // 是否鼠标右键控制旋转
    public bool isRightMouseRotate;

    private Vector3 playerAngle;
    private Vector3 cameraAngle;

    // Use this for initialization
    void Start()
    {
        playerAngle = transform.localEulerAngles;
        cameraAngle = cameraTsfm.localEulerAngles;
        Cursor.lockState = CursorLockMode.Confined;
    }
    
    // Update is called once per frame
    void Update()
    {
        if (!isRightMouseRotate || (isRightMouseRotate && Input.GetMouseButton(1)))
        {
            // 水平旋转
            playerAngle.y += Input.GetAxis("Mouse X") * mousespeed;
            //playerAngle.y = Mathf.Clamp(playerAngle.y,horizontalAngleRange.x, horizontalAngleRange.y);
            transform.localEulerAngles = playerAngle;
        
            // 垂直旋转
            cameraAngle.x -= Input.GetAxis("Mouse Y") * mousespeed;
            cameraAngle.x = Mathf.Clamp(cameraAngle.x,verticalAngleRange.x, verticalAngleRange.y);
            cameraTsfm.localEulerAngles = cameraAngle;
        }
    }
}