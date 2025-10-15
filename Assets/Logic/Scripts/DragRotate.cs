using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DragRotate : MonoBehaviour
{
    Vector3 mPrevPos = Vector3.zero;
    Vector3 mPosDelta = Vector3.zero;

    public float speed = 20;
    public Transform target;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void ResetRotation()
    {
        target.rotation = Quaternion.identity;
    }

    // Update is called once per frame
    void Update()
    {
        //if (EventSystem.current.IsPointerOverGameObject())
        //{
        //    Debug.LogError("无效的点击");
        //    return;
        //}
        
        if (Input.GetMouseButton(0))
        {
            mPosDelta = (Input.mousePosition - mPrevPos) * Time.deltaTime * speed;
            target.Rotate(target.up, -mPosDelta.x, Space.World);
            //target.Rotate(Camera.main.transform.up, -mPosDelta.x, Space.World);
            //target.Rotate(Camera.main.transform.right, mPosDelta.y, Space.World);
        }
        mPrevPos = Input.mousePosition;
    }
}
