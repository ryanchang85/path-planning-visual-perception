using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using HeXrPluginsDLL.HeXrDataStruct;
using System;
using System.Runtime.InteropServices;


namespace HeXrPluginsDLL
{
    public class HeXrController : MonoBehaviour
    {
        public bool isD3D12 = false;
        public bool isBackRender = true;
        public bool isFrontRender = true;
        public int MaxFrames = 60;
        public Camera FrontCamera;
        public Camera BackCamera;
        public Camera MainCamera;

        [HideInInspector]
        public CustomRenderTexture backRenderTex;
        [HideInInspector]
        public CustomRenderTexture frontRenderTex;
        [HideInInspector]
        public RenderTexture tempBackRenderTex;
        [HideInInspector]
        public RenderTexture tempFrontRenderTex;
        [HideInInspector]
        public uint mBackStreamHandle = 0;
        [HideInInspector]
        public uint mForeStreamHandle = 0;
        [HideInInspector]
        public int arraySize = 0;
        [HideInInspector]
        public bool isUpdata = false;
        private bool isInit = false;
        private HeXrTransceiverCameraData[] pCameraDataArray = null;

        private Vector3 v3 = Vector3.zero;
        private HeXrCamera hexrFrontCamera = null;
        private HeXrCamera hexrBackCamera = null;

        private Vector3 back_camera_begin_pos = Vector3.zero;
        private Quaternion back_camera_begin_rota = Quaternion.identity;
        private Vector3 front_camera_begin_pos = Vector3.zero;
        private Quaternion front_camera_begin_rota = Quaternion.identity;

        private Camera targe_camera = null;
        private int defalutLayerNum = 0;
        private int frontLayerNum = 0;

        private void Awake()
        {
            Application.runInBackground = true;
            Camera.SetupCurrent(MainCamera);
        }

        // Start is called before the first frame update
        void Start()
        {
            hexrFrontCamera = FrontCamera.GetComponent<HeXrCamera>();
            hexrBackCamera = BackCamera.GetComponent<HeXrCamera>();

            back_camera_begin_pos = BackCamera.transform.position;
            back_camera_begin_rota = BackCamera.transform.rotation;

            front_camera_begin_pos = FrontCamera.transform.position;
            front_camera_begin_rota = FrontCamera.transform.rotation;

            if (MaxFrames > -1 && MaxFrames != 0)
                Application.targetFrameRate = MaxFrames;
            else if (MaxFrames <= -1)
                Application.targetFrameRate = -1;

            hexrBackCamera.gameObject.SetActive(true);
            hexrFrontCamera.gameObject.SetActive(true);
            InitializeOnLoad.isChangeScene = false;

            defalutLayerNum = 0;
            frontLayerNum = AutoExportImpotLayer.GetLayerNum("FrontRenderLayer");

            InitHeXr();
        }

        public void CaptureCamera(Camera camera, int width, int height, HeXrCameraType cameraType)
        {
            if (camera.targetTexture == null)
            {
                switch (cameraType)
                {
                    case HeXrCameraType.HeXrCameraType_Back:
                        if (!backRenderTex)
                        {
                            backRenderTex = new CustomRenderTexture(width, height);
                            tempBackRenderTex = new CustomRenderTexture(width, height);
                            backRenderTex.material = new Material(Shader.Find("Lpy/ImageFlip"));
                            backRenderTex.material.mainTexture = backRenderTex;
                            backRenderTex.material.SetInt("_Ver", 1);
                        }
                        camera.targetTexture = backRenderTex;
                        break;
                    case HeXrCameraType.HeXrCameraType_Front:
                        if (!frontRenderTex)
                        {
                            frontRenderTex = new CustomRenderTexture(width, height);
                            tempFrontRenderTex = new CustomRenderTexture(width, height);
                            frontRenderTex.material = new Material(Shader.Find("Unlit/Mirror"));
                            frontRenderTex.material.mainTexture = frontRenderTex;
                            frontRenderTex.material.SetInt("_MirrorV", 1);
                        }
                        camera.targetTexture = frontRenderTex;
                        break;
                    case HeXrCameraType.HeXrCameraType_Expand:
                        break;
                    default:
                        break;
                }
            }
        }

        public void InitHeXr()
        {
            XrTransceiverError error = HeXrFunctionImport.HeXrTransceiverCheckVersion(HeXrFunctionImport.HeXrTransceiverVersion);
            IntPtr version_ptr = HeXrFunctionImport.HeXrTransceiverGetVersion();
            string version = Marshal.PtrToStringAnsi(version_ptr);
            Debug.Log(version);
            if (error != XrTransceiverError.XR_TRANSCEIVER_OK)
                return;
            HeXrFunctionImport.HeXrReceiverInitialize();
            HeXrFunctionImport.HeXrTransmitterInitialize(Utility.GetIP(Utility.address.IPv4), IntPtr.Zero, IntPtr.Zero, isD3D12);
            Debug.Log(Utility.GetIP(Utility.address.IPv4));
            if (mBackStreamHandle == 0)
                mBackStreamHandle = HeXrFunctionImport.HeXrTransmitterCreateStream();
            if (mForeStreamHandle == 0)
                mForeStreamHandle = HeXrFunctionImport.HeXrTransmitterCreateStream();
            isInit = true;
        }

        public void SetCameraRender(bool isRedner)
        {
            BackCamera.gameObject.SetActive(isRedner);
            FrontCamera.gameObject.SetActive(isRedner);
        }

        private void RenderByUser(HeXrCamera camera)
        {
            if (!InitializeOnLoad.isChangeScene)
            {
                switch (camera.CameraType)
                {
                    case HeXrCameraType.HeXrCameraType_Back:
                        BackCamera.Render();
                        break;
                    case HeXrCameraType.HeXrCameraType_Front:
                        FrontCamera.Render();
                        break;
                    case HeXrCameraType.HeXrCameraType_Expand:
                        break;
                    case HeXrCameraType.HeXrCameraType_None:
                        break;
                    default:
                        break;
                }
            }
        }

        // Update is called once per frame
        void Update()
        {
            if (isInit)
            {
                isUpdata = true;
                XrTransceiverError error = XrTransceiverError.XR_TRANSCEIVER_OK;
                HeXrFunctionImport.HeXrReceiverReadDataLock();
                arraySize = HeXrFunctionImport.HeXrReceiverGetDataCount();
                if (arraySize > 0)
                {
                    if (pCameraDataArray != null && pCameraDataArray.Length != arraySize)
                        pCameraDataArray = null;
                    if (pCameraDataArray == null)
                    {
                        pCameraDataArray = new HeXrTransceiverCameraData[arraySize];
                        for (int i = 0; i < arraySize; ++i)
                        {
                            pCameraDataArray[i] = new HeXrTransceiverCameraData();
                            pCameraDataArray[i].trackerID = new byte[38];
                            pCameraDataArray[i].trackerName = new byte[64];
                        }
                    }
                    HeXrFunctionImport.GetHeXrCameraDataArray(arraySize, ref pCameraDataArray);
                }
                HeXrFunctionImport.HeXrReceiverReadDataUnlock();

                targe_camera = null;
                if (error == XrTransceiverError.XR_TRANSCEIVER_OK && arraySize > 0)
                {
                    //do rendering for each camera data with different type
                    for (int i = 0; i < arraySize; i++)
                    {
                        HeXrTransceiverCameraData camData = pCameraDataArray[i];
                        if (camData.cameraType == HeXrCameraType.HeXrCameraType_Back)
                        {
                            targe_camera = BackCamera;
                            SetCameraRotate(BackCamera, hexrBackCamera, camData);
                            SetCameraTransform(BackCamera, hexrBackCamera, camData);
                            SetCameraFOV(BackCamera, camData.fovV);
                            hexrBackCamera.camData = camData;
                            //do transmit
                            if (!backRenderTex)
                            {
                                CaptureCamera(BackCamera, camData.resolutionW, camData.resolutionH, camData.cameraType);
                            }
                            if (isBackRender)
                                RenderByUser(hexrBackCamera);
                        }
                        else if (camData.cameraType == HeXrCameraType.HeXrCameraType_Front)
                        {
                            if (targe_camera == null)
                                targe_camera = FrontCamera;
                            //do foreground layer rendering with transparent background
                            SetCameraRotate(FrontCamera, hexrFrontCamera, camData);
                            SetCameraTransform(FrontCamera, hexrFrontCamera, camData);
                            SetCameraFOV(FrontCamera, camData.fovV);
                            hexrFrontCamera.camData = camData;
                            //do transmit
                            if (!frontRenderTex)
                            {
                                CaptureCamera(FrontCamera, camData.resolutionW, camData.resolutionH, camData.cameraType);
                            }
                            if (isFrontRender)
                                RenderByUser(hexrFrontCamera);
                        }
                    }
                    if (targe_camera != null)
                    {
                        MainCamera.transform.position = targe_camera.transform.position;
                        MainCamera.transform.rotation = targe_camera.transform.rotation;
                        if (targe_camera == BackCamera)
                        {
                            MainCamera.cullingMask = 1 << defalutLayerNum;
                        }
                        else if (targe_camera == FrontCamera)
                        {
                            MainCamera.cullingMask = 1 << frontLayerNum;
                        }
                    }
                }
                isUpdata = false;
            }
        }

        private void SetCameraTransform(Camera camera, HeXrCamera hexrCamera ,HeXrTransceiverCameraData camData)
        {
            v3.x = camData.positionOffset.x / 1000f;
            v3.y = camData.positionOffset.y / 1000f;
            v3.z = -camData.positionOffset.z / 1000f;
            if (camData.cameraType == HeXrCameraType.HeXrCameraType_Back && hexrCamera.prePos != v3)
            {
                if (camera.transform.position != back_camera_begin_pos + (back_camera_begin_rota * v3.normalized) * v3.magnitude)
                    camera.transform.position = back_camera_begin_pos + (back_camera_begin_rota * v3.normalized) * v3.magnitude;
                hexrCamera.prePos = v3;
            }
            else if (camData.cameraType == HeXrCameraType.HeXrCameraType_Front && hexrCamera.prePos != v3)
            {
                if (camera.transform.position != front_camera_begin_pos + (front_camera_begin_rota * v3.normalized) * v3.magnitude)
                    camera.transform.position = front_camera_begin_pos + (front_camera_begin_rota * v3.normalized) * v3.magnitude;
                hexrCamera.prePos = v3;
            }        
        }

        private void SetCameraRotate(Camera camera, HeXrCamera hexrCamera,HeXrTransceiverCameraData camData)
        {
            v3.x = -camData.rotationOffset.y;
            v3.y = -camData.rotationOffset.x;
            v3.z = -camData.rotationOffset.z;

            if (camData.cameraType == HeXrCameraType.HeXrCameraType_Back && hexrCamera.preAngle != v3)
            {
                if (camera.transform.rotation != back_camera_begin_rota * Quaternion.Euler(v3))
                    camera.transform.rotation = back_camera_begin_rota * Quaternion.Euler(v3);
                hexrCamera.preAngle = v3;
            }
            else if (camData.cameraType == HeXrCameraType.HeXrCameraType_Front && hexrCamera.preAngle != v3)
            {
                if (camera.transform.rotation != front_camera_begin_rota * Quaternion.Euler(v3))
                    camera.transform.rotation = front_camera_begin_rota * Quaternion.Euler(v3);
                hexrCamera.preAngle = v3;
            }
     
        }
        private void SetCameraFOV(Camera camera, double val)
        {
            if (camera.fieldOfView != (float)val)
                camera.fieldOfView = (float)val;
        }

        private void OnDestroy()
        {
            if (BackCamera)
            {
                BackCamera.targetTexture = null;
                Destroy(backRenderTex);
                backRenderTex = null;
            }

            if (FrontCamera)
            {
                FrontCamera.targetTexture = null;
                Destroy(frontRenderTex);
                frontRenderTex = null;
            }

            if (mBackStreamHandle != 0)
                HeXrFunctionImport.HeXrTransmitterDestroyStream(ref mBackStreamHandle);
            if (mForeStreamHandle != 0)
                HeXrFunctionImport.HeXrTransmitterDestroyStream(ref mForeStreamHandle);

            HeXrFunctionImport.HeXrReceiverRelease();
            HeXrFunctionImport.HeXrTransmitterRelease();

            Resources.UnloadUnusedAssets();
            GC.Collect();
        }
    }
}
