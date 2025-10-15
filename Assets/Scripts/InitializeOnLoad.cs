using HeXrPluginsDLL;
using HeXrPluginsDLL.HeXrDataStruct;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public class InitializeOnLoad
{
    private static HeXrTransceiverUnityCmd pCmdData;
    private static List<string> sceneList = new List<string>();
    private static List<string> animList = new List<string>();
    public static bool isChangeScene = false;
    private static string sceneJson = "";
    private static string animJson = "";

    static InitializeOnLoad()
    {
        if(pCmdData.name == null)
            pCmdData.name = new byte[256];
        if (pCmdData.programeID == null)
            pCmdData.programeID = new byte[256];
        EditorApplication.playModeStateChanged += PlayerModeChange;
        EditorApplication.quitting += Quitting;
    }

    static void Update()
    {
        if(EditorApplication.isPlaying)
            UnityCmdProcess();
    }
    static void PlayerModeChange(PlayModeStateChange state)
    {
        if(state == PlayModeStateChange.EnteredPlayMode)
        {
            EditorApplication.update += Update;
            SceneManager.sceneLoaded += OnSceneLoaded;
            HeXrFunctionImport.HeXrUECmdReceiverInitialize();
            sceneList = Utility.GetSceneList();
            animList = Utility.GetAnimList();
        }
        if(state == PlayModeStateChange.ExitingPlayMode)
        {
            HeXrFunctionImport.HeXrUECmdReceiverInitialize();
            EditorApplication.update -= Update;
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        animList.Clear();
        animList = Utility.GetAnimList();
    }

    static void Quitting()
    {
        //HeXrFunctionImport.HeXrUECmdReceiverInitialize();
    }

    private static void UnityCmdProcess()
    {
        XrTransceiverError error = XrTransceiverError.XR_TRANSCEIVER_INVALID_PARAM;
        HeXrFunctionImport.HeXrUECmdReceiverReadDataLock();
        int count = HeXrFunctionImport.HeXrUECmdReceiverGetDataCount();
        if (count > 0)
        {
            error = HeXrFunctionImport.GetHeXrCmdData(ref pCmdData);
        }
        HeXrFunctionImport.HeXrUECmdReceiverReadDataUnlock();

        if (error == XrTransceiverError.XR_TRANSCEIVER_OK && count > 0)
        {
            switch (pCmdData.cmd)
            {
                case UnityCmd.CTRL_CMD_INVALID:
                    break;
                case UnityCmd.CTRL_CMD_LEVEL_ENUM:
                    {
                        string str = Encoding.UTF8.GetString(pCmdData.programeID);
                        string programId = str.Replace("\0", "");
                        if (programId == "")
                            programId = null;
                        sceneJson = Utility.GetSceneJson(sceneList, (int)pCmdData.cmd, programId);
                        HeXrFunctionImport.HeXrUECmdReceiverResp(sceneJson);
                    }
                    break;
                case UnityCmd.CTRL_CMD_LEVEL_LOAD:
                    {
                        string str = Encoding.UTF8.GetString(pCmdData.name);
                        string sceneName = str.Replace("\0", "");
                        var idx = sceneList.IndexOf(sceneName);
                        if (idx != -1)
                        {
                            isChangeScene = true;
                            SceneManager.LoadScene(idx);
                        }
                    }
                    break;
                case UnityCmd.CTRL_CMD_LEVEL_UNLOAD:
                    {
                        string str = Encoding.UTF8.GetString(pCmdData.name);
                        string sceneName = str.Replace("\0", "");
                        var idx = sceneList.IndexOf(sceneName);
                        if (idx != -1 && sceneName == SceneManager.GetActiveScene().name)
                        {
                            isChangeScene = true;
                        }
                    }
                    break;
                case UnityCmd.CTRL_CMD_SEQ_ENUM:
                    {
                        string str = Encoding.UTF8.GetString(pCmdData.programeID);
                        string programId = str.Replace("\0", "");
                        if (programId == "")
                            programId = null;
                        animJson = Utility.GetAnimationJson(animList, (int)pCmdData.cmd, programId);
                        HeXrFunctionImport.HeXrUECmdReceiverResp(animJson);
                    }
                    break;
                case UnityCmd.CTRL_CMD_SEQ_PLAY:
                    {
                        string str = Encoding.UTF8.GetString(pCmdData.name);
                        string objClipName = str.Replace("\0", "");
                        if (Utility.animDic.ContainsKey(objClipName))
                        {
                            string[] slipt_arr = objClipName.Split('.');
                            var obj = Utility.animDic[objClipName] as GameObject;
                            var animator = obj.GetComponent<Animator>();
                            if (animator)
                            {
                                int layer = Utility.animLayerDic[objClipName];
                                animator.speed = 1.0f;
                                animator.Play(slipt_arr[1], layer, 0f);
                            }
                            else
                            {
                                var animation = obj.GetComponent<Animation>();
                                if (animation)
                                {
                                    animation[slipt_arr[1]].speed = 1.0f;
                                    animation.Play(slipt_arr[1]);
                                    animation[slipt_arr[1]].time = 0;
                                    animation.Sample();
                                }
                            }
                        }
                    }
                    break;
                case UnityCmd.CTRL_CMD_SEQ_STOP:
                    {
                        string str = Encoding.UTF8.GetString(pCmdData.name);
                        string objClipName = str.Replace("\0", "");
                        if (Utility.animDic.ContainsKey(objClipName))
                        {
                            string[] slipt_arr = objClipName.Split('.');
                            var obj = Utility.animDic[objClipName] as GameObject;
                            var animator = obj.GetComponent<Animator>();
                            if (animator)
                            {
                                animator.speed = 0;
                            }
                            else
                            {
                                var animation = obj.GetComponent<Animation>();
                                if (animation)
                                {
                                    animation[slipt_arr[1]].speed = 0;
                                }
                            }
                        }
                    }
                    break;
                case UnityCmd.CTRL_CMD_SEQ_PAUSE:
                    {
                        string str = Encoding.UTF8.GetString(pCmdData.name);
                        string objClipName = str.Replace("\0", "");
                        if (Utility.animDic.ContainsKey(objClipName))
                        {
                            string[] slipt_arr = objClipName.Split('.');
                            var obj = Utility.animDic[objClipName] as GameObject;
                            var animator = obj.GetComponent<Animator>();
                            if (animator)
                            {
                                animator.speed = 0;
                            }
                            else
                            {
                                var animation = obj.GetComponent<Animation>();
                                if (animation)
                                {
                                    animation[slipt_arr[1]].speed = 0;
                                }
                            }
                        }
                    }
                    break;
                default:
                    break;
            }
        }
    }

 }
