using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using HeXrPluginsDLL;
using HeXrPluginsDLL.HeXrDataStruct;
using System;
using UnityEngine.Rendering;

namespace HeXrPluginsDLL
{
    public class HeXrCamera : MonoBehaviour
    {
        public bool UseCompress = true;
        public bool OldCompressMethod = false;
        public XrImageQuality ImageQuality = XrImageQuality.Normal;
        public HeXrController Ctrl;
        public HeXrCameraType CameraType;
        public List<GameObject> UnBackRenderList;
        public List<GameObject> FrontRenderList;

        [HideInInspector]
        public HeXrTransceiverCameraData camData;
        [HideInInspector]
        public Vector3 prePos = Vector3.zero;
        [HideInInspector]
        public Vector3 preAngle = Vector3.zero;
        private IntPtr pD3D11BackTexture;
        private IntPtr pD3D11FrontTexture;

        public enum XrImageQuality
        {
            Low = XrTransmitterImageQuality.XR_TRANSMITTER_IMAGE_QUALITY_LOW,
            Normal = XrTransmitterImageQuality.XR_TRANSMITTER_IMAGE_QUALITY_NORMAL,
            High = XrTransmitterImageQuality.XR_TRANSMITTER_IMAGE_QUALITY_HIGH,
            VeryHigh = XrTransmitterImageQuality.XR_TRANSMITTER_IMAGE_QUALITY_VERY_HIGH
        }

        void Awake()
        {
            int unBackLayerNum = AutoExportImpotLayer.GetLayerNum("UnBackRenderLayer");
            int frontLayerNum = AutoExportImpotLayer.GetLayerNum("FrontRenderLayer");
            foreach (var item in UnBackRenderList)
            {
                if (item != null)
                {
                    item.layer = unBackLayerNum;
                    FindChild(item, unBackLayerNum);
                }
                   
            }
            foreach (var item in FrontRenderList)
            {
                if (item != null)
                {
                    item.layer = frontLayerNum;
                    FindChild(item, frontLayerNum);
                }
            }
            if (CameraType == HeXrCameraType.HeXrCameraType_Front)
            {
                GetComponent<Camera>().cullingMask = 1 << frontLayerNum;
            }

            RenderPipelineManager.endFrameRendering += RenderPipelineManager_endFrameRendering;
        }

        void FindChild(GameObject child, int layer)
        {
            //利用for循环 获取物体下的全部子物体
            for (int c = 0; c < child.transform.childCount; c++)
            {
                //如果子物体下还有子物体 就将子物体传入进行回调查找 直到物体没有子物体为止
                if (child.transform.GetChild(c).childCount > 0)
                {
                    FindChild(child.transform.GetChild(c).gameObject, layer);
                }
                else
                {
                    child.transform.GetChild(c).gameObject.layer = layer;
                }
            }
        }


        private void Start()
        {

        }

        private void RenderPipelineManager_endFrameRendering(ScriptableRenderContext context, Camera[] camera)
        {
            PostTexture();
        }

        private IEnumerator OnPostRender()
        {
            yield return new WaitForEndOfFrame();
            PostTexture();
        }

        private void PostTexture()
        {
            if (CameraType == camData.cameraType && camData.cameraType == HeXrCameraType.HeXrCameraType_Back)
            {
                if (Ctrl.mBackStreamHandle != 0)
                {
                    if (Ctrl.backRenderTex)
                    {
                        RenderTexture tmp = RenderTexture.active;
                        Ctrl.tempBackRenderTex = CustomRenderTexture.GetTemporary(Ctrl.backRenderTex.width, Ctrl.backRenderTex.height, 0, RenderTextureFormat.BGRA32);
                        RenderTexture.active = Ctrl.tempBackRenderTex;
                        Graphics.Blit(Ctrl.backRenderTex, Ctrl.tempBackRenderTex, Ctrl.backRenderTex.material);
                        pD3D11BackTexture = Ctrl.tempBackRenderTex.GetNativeTexturePtr();
                        HeXrFunctionImport.HeXrTransmitterSendFrame(Ctrl.mBackStreamHandle, pD3D11BackTexture, ref camData, false, UseCompress, OldCompressMethod, (XrTransmitterImageQuality)ImageQuality);
                        camData.cameraType = HeXrCameraType.HeXrCameraType_None;
                        RenderTexture.active = tmp;
                        CustomRenderTexture.ReleaseTemporary(Ctrl.tempBackRenderTex);
                    }
                }
            }
            if (CameraType == camData.cameraType && camData.cameraType == HeXrCameraType.HeXrCameraType_Front)
            {
                if (Ctrl.mForeStreamHandle != 0)
                {
                    if (Ctrl.frontRenderTex)
                    {
                        RenderTexture tmp = RenderTexture.active;
                        Ctrl.tempFrontRenderTex = CustomRenderTexture.GetTemporary(Ctrl.frontRenderTex.width, Ctrl.frontRenderTex.height, 0, RenderTextureFormat.ARGB32);
                        RenderTexture.active = Ctrl.tempFrontRenderTex;
                        Graphics.Blit(Ctrl.frontRenderTex, Ctrl.tempFrontRenderTex, Ctrl.frontRenderTex.material);
                        pD3D11FrontTexture = Ctrl.tempFrontRenderTex.GetNativeTexturePtr();
                        HeXrFunctionImport.HeXrTransmitterSendFrame(Ctrl.mForeStreamHandle, pD3D11FrontTexture, ref camData, true, UseCompress, OldCompressMethod, (XrTransmitterImageQuality)ImageQuality);
                        camData.cameraType = HeXrCameraType.HeXrCameraType_None;
                        RenderTexture.active = tmp;
                        CustomRenderTexture.ReleaseTemporary(Ctrl.tempFrontRenderTex);
                    }
                }
            }
        }

        private void OnDestroy()
        {
            RenderPipelineManager.endFrameRendering -= RenderPipelineManager_endFrameRendering;
        }
    }
}
