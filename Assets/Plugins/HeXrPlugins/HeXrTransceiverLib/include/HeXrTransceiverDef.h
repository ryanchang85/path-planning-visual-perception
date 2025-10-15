#pragma once
#include <string>

#define HE_XR_STREAM_HANDLE_INVALID (0)

typedef unsigned int HeXrStreamHandle;

/* Should be exactly as defined eCameraTypeFlag*/
enum HeXrCameraType
{
	HeXrCameraType_Back = 0,		// 背景
	HeXrCameraType_Front = 1,		// 前景
	HeXrCameraType_External = 2,	// 外视锥
	HeXrCameraType_Expand = 3,		// 扩展
	HeXrCameraType_PPTBack = 4,		// PPT背景
	HeXrCameraType_PPTFront = 5,	// PPT前景
	HeXrCameraType_Front2 = 6,		// 前景2
	HeXrCameraType_Front3 = 7,		// 前景3
	HeXrCameraType_None			// 未知
};

enum XrTransceiverError
{
	XR_TRANSCEIVER_OK = 0,
	XR_TRANSCEIVER_WRONG_VERSION = 1,
	XR_TRANSCEIVER_NOT_INITIALIZED = 2,
	XR_TRANSCEIVER_HARDWARE_NOT_SUPPORT = 3,
	XR_TRANSCEIVER_INVALID_PARAM = 4
};

enum XrTransmitterImageQuality
{
	XR_TRANSMITTER_IMAGE_QUALITY_LOW = 0,
	XR_TRANSMITTER_IMAGE_QUALITY_NORMAL = 1,
	XR_TRANSMITTER_IMAGE_QUALITY_HIGH = 2,
	XR_TRANSMITTER_IMAGE_QUALITY_VERY_HIGH = 3
};

struct HeVector3D
{
	float x;
	float y;
	float z;

	HeVector3D()
	{
		this->x = this->y = this->z = 0;
	}

	HeVector3D(float x, float y, float z)
	{
		this->x = x;
		this->y = y;
		this->z = z;
	}
};

struct HeRect
{
	int x;
	int y;
	int w;
	int h;
	HeRect()
	{
		this->x = this->y = this->w = this->h = 0;
	}

	HeRect(int x, int y, float w, int h)
	{
		this->x = x;
		this->y = y;
		this->w = w;
		this->h = h;
	}
};


struct HeXrTransceiverCameraData
{
	HeVector3D position, rotation, positionTracker;
	HeVector3D positionOffset, rotationOffset, rotationTracker;
	double fovH, fovV, fovHOriginal, fovVOriginal, fovHTracker, fovVTracker;
	int resolutionW, resolutionH;
	float UEFocus, UEIris;
	int UEFocusPlane;							// 0未设置，1开启，2关闭
	__int64 sendEngineTime;						// 引擎时间
	__int64 sendTrackProgress;					// 时间轴进度
	HeXrCameraType cameraType;
	int cameraFlag;
	HeRect viewport;
	HeRect window;
	float DistortK1, DistortK2, DistortK3, DistortP1, DistortP2, DistortCX, DistortCY, DistortFX, DistortFY, PAWidth, PAHeight;
	int trackerIDLen, trackerNameLen, programIDLen;
	char trackerID[38];
	char trackerName[64];
	char programID[38];

	HeXrTransceiverCameraData()
	{
		fovH = fovV = 0;
		fovHOriginal = fovVOriginal = 0;
		fovHTracker = fovVTracker = 0;
		resolutionW = 0;
		resolutionH = 0;
		sendTrackProgress = 0;
		UEFocus = UEIris = 0;
		UEFocusPlane = 0;
		cameraType = HeXrCameraType_Back;
		cameraFlag = 0;
		trackerIDLen = trackerNameLen = 0;
		DistortK1 = DistortK2 = DistortK3 = DistortP1 = DistortP2 = DistortCX = DistortCY = DistortFX = DistortFY = PAWidth = PAHeight = 0;
	}
};

struct HeXrTransceiverFrameData
{
	HeXrStreamHandle handle;
	void* pResourceTexture;
	HeXrTransceiverCameraData cameraData;
	bool hasAlpha, useCompress, oldCompressMethod;
	XrTransmitterImageQuality imageQuality;
	HeXrTransceiverFrameData() : handle(0), pResourceTexture(nullptr), cameraData(), hasAlpha(false), useCompress(false), oldCompressMethod(false), imageQuality(XR_TRANSMITTER_IMAGE_QUALITY_NORMAL) { }
	HeXrTransceiverFrameData(HeXrStreamHandle _handle, void* _pResourceTexture, const HeXrTransceiverCameraData& _camData, bool _hasAlpha, bool _useCompress, bool _oldCompressMethod, XrTransmitterImageQuality _imageQuality)
		: handle(_handle), pResourceTexture(_pResourceTexture), cameraData(_camData), hasAlpha(_hasAlpha), useCompress(_useCompress), oldCompressMethod(_oldCompressMethod), imageQuality(_imageQuality) { }
};

typedef enum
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

	CTRL_CMD_SWITCH_NDIMODE,
}UECmd;


#define CMD_NAME_LEN 256

struct HeXrTransceiverUECmd
{
	UECmd cmd;
	char name[CMD_NAME_LEN];
	char programeID[CMD_NAME_LEN];
	float startTime;
	float playRate;
	float playDuration;
	int keyMsg;

	~HeXrTransceiverUECmd()
	{
		memset(this->name, 0, CMD_NAME_LEN);
		memset(this->programeID, 0, CMD_NAME_LEN);
		cmd = CTRL_CMD_INVALID;
		startTime = 0.0;
		playRate = 1.0;
		playDuration = -1;
		keyMsg = 0;
	}

	HeXrTransceiverUECmd()
	{
		memset(this->name, 0, CMD_NAME_LEN);
		memset(this->programeID, 0, CMD_NAME_LEN);
		cmd = CTRL_CMD_INVALID;
		startTime = 0.0;
		playRate = 1.0;
		playDuration = -1;
		keyMsg = 0;
	}

	HeXrTransceiverUECmd(UECmd cmd, const char* progID)
	{
		memset(this->name, 0, CMD_NAME_LEN);
		memset(this->programeID, 0, CMD_NAME_LEN);
		memcpy(this->programeID, progID, strlen(progID));
		this->cmd = cmd;
		startTime = 0.0;
		playRate = 1.0;
		playDuration = -1;
		keyMsg = 0;
	}

	HeXrTransceiverUECmd(const char* name, UECmd cmd, const char* progID)
	{
		memset(this->name, 0, CMD_NAME_LEN);
		memcpy(this->name, name, strlen(name));
		memset(this->programeID, 0, CMD_NAME_LEN);
		memcpy(this->programeID, progID, strlen(progID));
		this->cmd = cmd;
		startTime = 0.0;
		playRate = 1.0;
		playDuration = -1;
		keyMsg = 0;
	}

	HeXrTransceiverUECmd(const char* name, UECmd cmd, const char* progID, int keyMsg)
	{
		memset(this->name, 0, CMD_NAME_LEN);
		memcpy(this->name, name, strlen(name));
		memset(this->programeID, 0, CMD_NAME_LEN);
		memcpy(this->programeID, progID, strlen(progID));
		this->cmd = cmd;
		startTime = 0.0;
		playRate = 1.0;
		playDuration = -1;
		this->keyMsg = keyMsg;
	}

	HeXrTransceiverUECmd(const char* name, UECmd cmd, const char* progID, float startTime, float playRate, float playDuration)
	{
		memset(this->name, 0, CMD_NAME_LEN);
		memcpy(this->name, name, strlen(name));
		memset(this->programeID, 0, CMD_NAME_LEN);
		memcpy(this->programeID, progID, strlen(progID));
		this->cmd = cmd;
		this->startTime = startTime;
		this->playRate = playRate;
		this->playDuration = playDuration;
		this->keyMsg = 0;
	}

	HeXrTransceiverUECmd& operator = (const HeXrTransceiverUECmd& other)
	{
		if (this == &other)
			return *this;
		memset(this->name, 0, CMD_NAME_LEN);
		memcpy(this->name, other.name, strlen(other.name));
		memset(this->programeID, 0, CMD_NAME_LEN);
		memcpy(this->programeID, other.programeID, strlen(other.programeID));
		this->cmd = other.cmd;
		this->startTime = other.startTime;
		this->playRate = other.playRate;
		this->playDuration = other.playDuration;
		this->keyMsg = other.keyMsg;
		return *this;
	}

	HeXrTransceiverUECmd(const HeXrTransceiverUECmd& other)
	{
		if (this == &other)
			return;
		memset(this->name, 0, CMD_NAME_LEN);
		memcpy(this->name, other.name, strlen(other.name));
		memset(this->programeID, 0, CMD_NAME_LEN);
		memcpy(this->programeID, other.programeID, strlen(other.programeID));
		this->cmd = other.cmd;
		this->startTime = other.startTime;
		this->playRate = other.playRate;
		this->playDuration = other.playDuration;
		this->keyMsg = other.keyMsg;
	}
};

