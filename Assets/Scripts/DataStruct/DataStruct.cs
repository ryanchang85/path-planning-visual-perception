using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Runtime.InteropServices;

namespace HeXrPluginsDLL
{
	namespace HeXrDataStruct
	{
		public enum HeXrCameraType
		{
			HeXrCameraType_Back = 0,    //前景
			HeXrCameraType_Front = 1,   //背景
			HeXrCameraType_External = 2,   //外视锥
			HeXrCameraType_Expand = 3,      // 扩展
			HeXrCameraType_PPTBack = 4,     // PPT背景
            HeXrCameraType_PPTFront = 5,    // PPT前景
            HeXrCameraType_Front2 = 6,      // 前景2
            HeXrCameraType_Front3 = 7,      // 前景3
            HeXrCameraType_None
		}

		public enum XrTransceiverError
		{
			XR_TRANSCEIVER_OK = 0,
			XR_TRANSCEIVER_WRONG_VERSION = 1,
			XR_TRANSCEIVER_NOT_INITIALIZED = 2,
			XR_TRANSCEIVER_HARDWARE_NOT_SUPPORT = 3,
			XR_TRANSCEIVER_INVALID_PARAM = 4,
			XR_TRANSCEIVER_NULL = 5
		}

		public enum XrTransmitterImageQuality
		{
			XR_TRANSMITTER_IMAGE_QUALITY_LOW = 0,
			XR_TRANSMITTER_IMAGE_QUALITY_NORMAL = 1,
			XR_TRANSMITTER_IMAGE_QUALITY_HIGH = 2,
			XR_TRANSMITTER_IMAGE_QUALITY_VERY_HIGH = 3
		}

		public enum UnityCmd
{
			CTRL_CMD_INVALID = 0,
			CTRL_CMD_LEVEL_ENUM,
			CTRL_CMD_LEVEL_LOAD,
			CTRL_CMD_LEVEL_UNLOAD,
			CTRL_CMD_SEQ_ENUM,
			CTRL_CMD_SEQ_PLAY,
			CTRL_CMD_SEQ_STOP,
			CTRL_CMD_SEQ_PAUSE,
			CTRL_CMD_KEY_MSG,
			CTRL_CMD_SWITCH_NDIMODE
		}

		[StructLayout(LayoutKind.Sequential)]
		public struct HeXrTransceiverUnityCmd
		{
			[MarshalAs(UnmanagedType.U4)]
			public UnityCmd cmd;
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
			public byte[] name;
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
			public byte[] programeID;
			[MarshalAs(UnmanagedType.U4)]
			public float startTime;
			[MarshalAs(UnmanagedType.U4)]
			public float playRate;
			[MarshalAs(UnmanagedType.U4)]
			public float playDuration;
            [MarshalAs(UnmanagedType.U4)]
            public int keyMsg;
        }

        [StructLayout(LayoutKind.Sequential)]
		public struct HeVector3D
		{
			[MarshalAs(UnmanagedType.U4)]
			public float x;
			[MarshalAs(UnmanagedType.U4)]
			public float y;
			[MarshalAs(UnmanagedType.U4)]
			public float z;

			public HeVector3D(float x, float y, float z)
			{
				this.x = x;
				this.y = y;
				this.z = z;
			}
		}

		[StructLayout(LayoutKind.Sequential)]
		public struct HeRect
		{
			[MarshalAs(UnmanagedType.U4)]
			public int x;
			[MarshalAs(UnmanagedType.U4)]
			public int y;
			[MarshalAs(UnmanagedType.U4)]
			public int w;
			[MarshalAs(UnmanagedType.U4)]
			public int h;

			public HeRect(int x, int y, int w, int h)
			{
				this.x = x;
				this.y = y;
				this.w = w;
				this.h = h;
			}
		}

		/// <summary>
		/// sizeof = 304
		/// </summary>

		[StructLayout(LayoutKind.Sequential)]
		public struct HeXrTransceiverCameraData
		{
			public HeVector3D position;
			public HeVector3D rotation;
            public HeVector3D positionTracker;
            public HeVector3D positionOffset;
			public HeVector3D rotationOffset;
			public HeVector3D rotationTracker;
			[MarshalAs(UnmanagedType.U8)]
			public double fovH;
			[MarshalAs(UnmanagedType.U8)]
			public double fovV;
			[MarshalAs(UnmanagedType.U8)]
			public double fovHOriginal;
			[MarshalAs(UnmanagedType.U8)]
			public double fovVOriginal;
            [MarshalAs(UnmanagedType.U8)]
            public double fovHTracker;
            [MarshalAs(UnmanagedType.U8)]
            public double fovVTracker;
            [MarshalAs(UnmanagedType.U4)]
			public int resolutionW;
			[MarshalAs(UnmanagedType.U4)]
			public int resolutionH;
            [MarshalAs(UnmanagedType.U4)]
            public float UEFocus;
            [MarshalAs(UnmanagedType.U4)]
            public float UEIris;
            [MarshalAs(UnmanagedType.U4)]
            public int UEFocusPlane;            // 0未设置，1开启，2关闭
			[MarshalAs(UnmanagedType.U8)]
			public Int64 sendEngineTime;        // 引擎时间
			[MarshalAs(UnmanagedType.U8)]                       
			public Int64 sendTrackProgress;     // 时间轴进度                
			[MarshalAs(UnmanagedType.U4)]
			public HeXrCameraType cameraType;
			[MarshalAs(UnmanagedType.U4)]
			public int cameraFlag;
			public HeRect viewport;
			public HeRect window;
			[MarshalAs(UnmanagedType.U4)]
			public float DistortK1;
			[MarshalAs(UnmanagedType.U4)]
			public float DistortK2;
			[MarshalAs(UnmanagedType.U4)]
			public float DistortK3;
			[MarshalAs(UnmanagedType.U4)]
			public float DistortP1;
			[MarshalAs(UnmanagedType.U4)]
			public float DistortP2;
			[MarshalAs(UnmanagedType.U4)]
			public float DistortCX;
			[MarshalAs(UnmanagedType.U4)]
			public float DistortCY;
			[MarshalAs(UnmanagedType.U4)]
			public float DistortFX;
			[MarshalAs(UnmanagedType.U4)]
			public float DistortFY;
			[MarshalAs(UnmanagedType.U4)]
			public float PAWidth;
			[MarshalAs(UnmanagedType.U4)]
			public float PAHeight;
			[MarshalAs(UnmanagedType.U4)]
			public int trackerIDLen;
			[MarshalAs(UnmanagedType.U4)]
			public int trackerNameLen;
			[MarshalAs(UnmanagedType.U4)]
			public int programIDLen;
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 38)]
			public byte[] trackerID;
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
			public byte[] trackerName;
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 38)]
			public byte[] programID;
		}
	}
}
