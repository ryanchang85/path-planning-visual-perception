#pragma once
#include "HeXrTransceiverDef.h"

#if defined(HEXRTRANSCEIVER_LIBRARY)
#  define HEXRTRANSCEIVER_EXPORT __declspec(dllexport)
#else
#  define HEXRTRANSCEIVER_EXPORT __declspec(dllimport)
#endif

static const char* HeXrTransceiverVersion = "2022.10.31";

/************************************************************************/
/*
Description:
	A data receiver and transmitter library to act with hecoos for xR renderer applications.

Usage :
	1) Initialize receiver and transmitter before using them. NOTE that both receiver and transmitter are single instance for each process.

	XrTransceiverError error = HeXrTransceiverCheckVersion(HeXrTransceiverVersion);
	if (error != XR_TRANSCEIVER_OK)
	{
		//version mismatch
		return;
	}

	HeXrReceiverInitialize();

	//localIP in IPV4 format of xxx.xxx.xxx.xxx
	HeXrTransmitterInitialize(localIP, pD3DDevice, pD3DDeviceContext, isD3D12);

	2) Keep checking for incoming camera data. Render each layer with corresponding camera type.
	Create each transmit stream for each camera type.

	while (true)
	{
		XrTransceiverError error = XR_TRANSCEIVER_OK;
		HeXrTransceiverCameraData *pCameraDataArray = nullptr;

		HeXrReceiverReadDataLock();
		int arraySize = HeXrReceiverGetDataCount();
		if (arraySize > 0)
		{
			pCameraDataArray = new HeXrTransceiverCameraData[arraySize];
			error = HeXrReceiverPopLatestData(pCameraDataArray, arraySize);
		}
		HeXrReceiverReadDataUnlock();

		if (error == XR_TRANSCEIVER_OK && arraySize > 0)
		{
			//do rendering for each camera data with different type
			for (int i = 0; i < arraySize; i++)
			{
				HeXrTransceiverCameraData camData = pCameraDataArray[i];
				if (camData.cameraType == HeXrCameraType_Back)
				{
					//do background layer rendering
					...
					//do transmit
					if (!mBackStreamHandle)
					{
						mBackStreamHandle = HeXrTransmitterCreateStream();
					}
					error = HeXrTransmitterSendFrame(mBackStreamHandle, pD3D11Texture, camData, false, true);
				}
				else if (camData.cameraType == HeXrCameraType_Front)
				{
					//do foreground layer rendering with transparent background
					...
					//do transmit
					if (!mForeStreamHandle)
					{
						mForeStreamHandle = HeXrTransmitterCreateStream();
					}
					error = HeXrTransmitterSendFrame(mForeStreamHandle, pD3D11Texture, camData, true, true);
				}
				else if (camData.cameraType == HeXrCameraType_Expand)
				{
					//do expand layer rendering
					...
					//do transmit
					if (!mExpandStreamHandle)
					{
						mExpandStreamHandle = HeXrTransmitterCreateStream();
					}
					error = HeXrTransmitterSendFrame(mExpandStreamHandle, pD3D11Texture, camData, false, true);
				}
			}

		}

		if (pCameraDataArray)
			delete pCameraDataArray;

		msleep(1);
	}

	//destroy each stream and transmitter/receiver
	HeXrTransmitterDestroyStream(&mBackStreamHandle);
	HeXrTransmitterDestroyStream(&mForeStreamHandle);
	HeXrTransmitterDestroyStream(&mExpandStreamHandle);

	HeXrReceiverRelease();
	HeXrTransmitterRelease();
*/
/************************************************************************/

extern "C"
{
	HEXRTRANSCEIVER_EXPORT XrTransceiverError HeXrTransceiverCheckVersion(const char* currentVersion);
	HEXRTRANSCEIVER_EXPORT const char* HeXrTransceiverGetVersion();

	//Xr Receiver API
	HEXRTRANSCEIVER_EXPORT void HeXrReceiverInitialize();
	HEXRTRANSCEIVER_EXPORT void HeXrReceiverRelease();
	HEXRTRANSCEIVER_EXPORT double HeXrReceiverGetReceiveFps();
	HEXRTRANSCEIVER_EXPORT XrTransceiverError HeXrReceiverReadDataLock();
	HEXRTRANSCEIVER_EXPORT XrTransceiverError HeXrReceiverReadDataUnlock();
	HEXRTRANSCEIVER_EXPORT int HeXrReceiverGetDataCount();
	HEXRTRANSCEIVER_EXPORT XrTransceiverError HeXrReceiverPopLatestData(HeXrTransceiverCameraData* pCamDataArray, int arraySize);

	//Xr UE CMD Receiver API
	HEXRTRANSCEIVER_EXPORT void HeXrUECmdReceiverInitialize();
	HEXRTRANSCEIVER_EXPORT void HeXrUECmdReceiverRelease();
	HEXRTRANSCEIVER_EXPORT double HeXrUECmdReceiverGetReceiveFps();
	HEXRTRANSCEIVER_EXPORT XrTransceiverError HeXrUECmdReceiverReadDataLock();
	HEXRTRANSCEIVER_EXPORT XrTransceiverError HeXrUECmdReceiverReadDataUnlock();
	HEXRTRANSCEIVER_EXPORT int HeXrUECmdReceiverGetDataCount();
	HEXRTRANSCEIVER_EXPORT XrTransceiverError HeXrUECmdReceiverPopLatestData(HeXrTransceiverUECmd* pCmdDataArray, int arraySize);
	HEXRTRANSCEIVER_EXPORT XrTransceiverError HeXrUECmdReceiverPopOneLatestData(HeXrTransceiverUECmd* pCmdData);
	HEXRTRANSCEIVER_EXPORT XrTransceiverError HeXrUECmdReceiverResp(const char* respData);

	//Xr Transmitter API
	/************************************************************************/
	/* Initialize transmitter. Support both D3D11 & D3D12.
	Set pD3DDeviceContext to nullptr for D3D12.	*/
	/************************************************************************/
	HEXRTRANSCEIVER_EXPORT void HeXrTransmitterInitialize(const char* localIP, void* pD3DDevice, void* pD3DDeviceContext, bool isD3D12);
	HEXRTRANSCEIVER_EXPORT void HeXrTransmitterRelease();
	HEXRTRANSCEIVER_EXPORT bool HeXrTransmitterCheckInitialized();
	HEXRTRANSCEIVER_EXPORT double HeXrTransmitterGetSendFps();
	HEXRTRANSCEIVER_EXPORT double HeXrTransmitterGetSendBps();
	HEXRTRANSCEIVER_EXPORT int HeXrTransmitterGetSendTimeMs();
	HEXRTRANSCEIVER_EXPORT HeXrStreamHandle HeXrTransmitterCreateStream();
	HEXRTRANSCEIVER_EXPORT void HeXrTransmitterDestroyStream(HeXrStreamHandle* pHandle);
	HEXRTRANSCEIVER_EXPORT void HeXrTransmitterSwitchNDIMode(int ndiMode);
	/************************************************************************/
	/* Transmit a D3D11 or D3D12 texture frame.								*/
	/************************************************************************/
	HEXRTRANSCEIVER_EXPORT XrTransceiverError HeXrTransmitterSendFrame(HeXrStreamHandle handle, void* pResourceTexture, const HeXrTransceiverCameraData& camData, bool hasAlpha, bool useCompress, bool oldCompressMethod, XrTransmitterImageQuality imageQuality);

	HEXRTRANSCEIVER_EXPORT XrTransceiverError HeXrTransmitterRecordFrame(HeXrStreamHandle handle, void* pResourceTexture, const HeXrTransceiverCameraData& camData, bool hasAlpha, bool useCompress, bool oldCompressMethod, XrTransmitterImageQuality imageQuality);
	HEXRTRANSCEIVER_EXPORT XrTransceiverError HeXrTransmitterSendFrameList();
}
