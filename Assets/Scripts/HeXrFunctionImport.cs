using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Runtime.InteropServices;
using HeXrPluginsDLL.HeXrDataStruct;
using System;

namespace HeXrPluginsDLL
{
    public class HeXrFunctionImport : MonoBehaviour
    {
        public static string HeXrTransceiverVersion = "2022.10.31";

        [DllImport("HeXrTransceiver")]
        public static extern XrTransceiverError HeXrTransceiverCheckVersion([MarshalAs(UnmanagedType.LPStr)] string currentVersion);
        [DllImport("HeXrTransceiver")]
        public static extern IntPtr HeXrTransceiverGetVersion();

        //Xr Receiver API
        [DllImport("HeXrTransceiver")]
        public static extern void HeXrReceiverInitialize();
        [DllImport("HeXrTransceiver")]
        public static extern void HeXrReceiverRelease();
        [DllImport("HeXrTransceiver")]
        public static extern double HeXrReceiverGetReceiveFps();
        [DllImport("HeXrTransceiver")]
        public static extern XrTransceiverError HeXrReceiverReadDataLock();
        [DllImport("HeXrTransceiver")]
        public static extern XrTransceiverError HeXrReceiverReadDataUnlock();
        [DllImport("HeXrTransceiver")]
        public static extern int HeXrReceiverGetDataCount();
        [DllImport("HeXrTransceiver")]
        public static extern XrTransceiverError HeXrReceiverPopLatestData(IntPtr pCamDataArray, int arraySize);

        //Xr UE CMD Receiver API
        [DllImport("HeXrTransceiver")]
        public static extern void HeXrUECmdReceiverInitialize();
        [DllImport("HeXrTransceiver")]
        public static extern void HeXrUECmdReceiverRelease();
        [DllImport("HeXrTransceiver")]
        public static extern double HeXrUECmdReceiverGetReceiveFps();
        [DllImport("HeXrTransceiver")]
        public static extern XrTransceiverError HeXrUECmdReceiverReadDataLock();
        [DllImport("HeXrTransceiver")]
        public static extern XrTransceiverError HeXrUECmdReceiverReadDataUnlock();
        [DllImport("HeXrTransceiver")]
        public static extern int HeXrUECmdReceiverGetDataCount();
        [DllImport("HeXrTransceiver")]
        public static extern XrTransceiverError HeXrUECmdReceiverPopLatestData(IntPtr pCmdDataArray, int arraySize);
        [DllImport("HeXrTransceiver")]
        public static extern XrTransceiverError HeXrUECmdReceiverPopOneLatestData(IntPtr pCmdData);
        [DllImport("HeXrTransceiver")]
        public static extern XrTransceiverError HeXrUECmdReceiverResp([MarshalAs(UnmanagedType.LPStr)] string respData);

        //Xr Transmitter API
        /************************************************************************/
        /* Initialize transmitter. Support both D3D11 & D3D12. 
        Set pD3DDeviceContext to nullptr for D3D12.	*/
        /************************************************************************/
        [DllImport("HeXrTransceiver")]
        public static extern void HeXrTransmitterInitialize([MarshalAs(UnmanagedType.LPStr)] string localIP, IntPtr pD3DDevice, IntPtr pD3DDeviceContext, bool isD3D12);
        [DllImport("HeXrTransceiver")]
        public static extern void HeXrTransmitterRelease();
        [DllImport("HeXrTransceiver")]
        public static extern double HeXrTransmitterGetSendFps();
        [DllImport("HeXrTransceiver")]
        public static extern int HeXrTransmitterGetSendTimeMs();
        [DllImport("HeXrTransceiver")]
        public static extern UInt32 HeXrTransmitterCreateStream();
        [DllImport("HeXrTransceiver")]
        public static extern void HeXrTransmitterDestroyStream(ref UInt32 pHandle);
        /************************************************************************/
        /* Transmit a D3D11 or D3D12 texture frame.								*/
        /************************************************************************/
        [DllImport("HeXrTransceiver")]
        public static extern XrTransceiverError HeXrTransmitterSendFrame(UInt32 handle, IntPtr pResourceTexture, ref HeXrTransceiverCameraData camData, bool hasAlpha, bool useCompress, bool oldCompressMethod, XrTransmitterImageQuality imageQuality);
        [DllImport("HeXrTransceiver")]
        public static extern XrTransceiverError HeXrTransmitterRecordFrame(UInt32 handle, IntPtr pResourceTexture, ref HeXrTransceiverCameraData camData, bool hasAlpha, bool useCompress, bool oldCompressMethod, XrTransmitterImageQuality imageQuality);
        [DllImport("HeXrTransceiver")]
        public static extern XrTransceiverError HeXrTransmitterSendFrameList();


        public static void GetHeXrCameraDataArray(int arraySize, ref HeXrTransceiverCameraData[] pCameraDataArray)
        {
            int size = Marshal.SizeOf(typeof(HeXrTransceiverCameraData));
            IntPtr arrayLeadPtr = Marshal.AllocHGlobal(size * arraySize);
            var error = HeXrReceiverPopLatestData(arrayLeadPtr, arraySize);
            for (int i = 0; i < arraySize; ++i)
            {
                IntPtr ptr = (IntPtr)(arrayLeadPtr.ToInt64() + i * size);
                if (error == XrTransceiverError.XR_TRANSCEIVER_OK)
                {
                    pCameraDataArray[i] = Marshal.PtrToStructure<HeXrTransceiverCameraData>(ptr);
                }
            }
            Marshal.FreeHGlobal(arrayLeadPtr);
        }

        public static void GetHeXrCmdDataArray(int arraySize, ref HeXrTransceiverUnityCmd[] pCmdDataArray)
        {
            int size = Marshal.SizeOf(typeof(HeXrTransceiverUnityCmd));
            IntPtr arrayLeadPtr = Marshal.AllocHGlobal(size * arraySize);
            var error = HeXrReceiverPopLatestData(arrayLeadPtr, arraySize);
            for (int i = 0; i < arraySize; ++i)
            {
                IntPtr ptr = (IntPtr)(arrayLeadPtr.ToInt64() + i * size);
                if (error == XrTransceiverError.XR_TRANSCEIVER_OK)
                {
                    pCmdDataArray[i] = Marshal.PtrToStructure<HeXrTransceiverUnityCmd>(ptr);
                }
            }
            Marshal.FreeHGlobal(arrayLeadPtr);
        }

        public static XrTransceiverError GetHeXrCmdData(ref HeXrTransceiverUnityCmd pCmdData)
        {
            int size = Marshal.SizeOf(typeof(HeXrTransceiverUnityCmd));
            IntPtr cmdDataPtr = Marshal.AllocHGlobal(size);
            var error = HeXrUECmdReceiverPopOneLatestData(cmdDataPtr);
            IntPtr ptr = (IntPtr)(cmdDataPtr.ToInt64());
            if(error == XrTransceiverError.XR_TRANSCEIVER_OK)
            {
                pCmdData = Marshal.PtrToStructure <HeXrTransceiverUnityCmd>(ptr);
            }
            Marshal.FreeHGlobal(cmdDataPtr);
            return error;
        }
    }
}
