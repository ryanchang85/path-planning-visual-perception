using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HeXrPluginsDLL
{
    public class Utility : MonoBehaviour
    {
        public static Dictionary<string, object> animDic = new Dictionary<string, object>();
        public static Dictionary<string, int> animLayerDic = new Dictionary<string, int>();

        public enum address
        {
            IPv4, IPv6
        }
        /// <summary>
        /// 获取本机IP
        /// </summary>
        /// <param name="Addfam">要获取的IP类型</param>
        /// <returns></returns>
        public static string GetIP(address fam)
        {
            if (fam == address.IPv6 && !Socket.OSSupportsIPv6)
            {
                return null;
            }
            string output = "";
            foreach (NetworkInterface item in NetworkInterface.GetAllNetworkInterfaces())
            {
                NetworkInterfaceType _type1 = NetworkInterfaceType.Wireless80211;
                NetworkInterfaceType _type2 = NetworkInterfaceType.Ethernet;

                if ((item.NetworkInterfaceType == _type1 || item.NetworkInterfaceType == _type2) && item.OperationalStatus == OperationalStatus.Up)
                {
                    foreach (UnicastIPAddressInformation ip in item.GetIPProperties().UnicastAddresses)
                    {
                        if (fam == address.IPv4)
                        {
                            if (ip.Address.AddressFamily == AddressFamily.InterNetwork)
                            {
                                output = ip.Address.ToString();
                            }
                        }
                        else if (fam == address.IPv6)
                        {
                            if (ip.Address.AddressFamily == AddressFamily.InterNetworkV6)
                            {
                                output = ip.Address.ToString();
                            }
                        }
                    }
                }
            }
            return output;
        }

        public static List<string> GetSceneList()
        {
            List<string> sceneList = new List<string>();
            int count = SceneManager.sceneCountInBuildSettings;
            for (int i = 0; i < count; i++)
            {
                var scene_path = SceneUtility.GetScenePathByBuildIndex(i);
                var split_arr = Regex.Split(scene_path, "Assets", RegexOptions.IgnoreCase);
                sceneList.Add(split_arr[1]);
            }
            return sceneList;
        }

        public static string GetSceneJson(List<string> scenelist, int type, string programId)
        {
            SceneJsonClass se = new SceneJsonClass();
            se.programid = programId;
            se.cmd = type;
            se.levels = scenelist;
            se.cur = scenelist[SceneManager.GetActiveScene().buildIndex];
            string sceneJson = JsonConvert.SerializeObject(se);
            return sceneJson;
        }

        public static List<string> GetAnimList()
        {
            animDic.Clear();
            animLayerDic.Clear();
            List<string> animList = new List<string>();
            var animatorObjects = FindObjectsOfType<Animator>();
            for (int i = 0; i < animatorObjects.Length; i++)
            {
                var animator = animatorObjects[i];
                var animatorCtrl = (AnimatorController)animator.runtimeAnimatorController;
                if (animatorCtrl)
                {
                    var layers = animatorCtrl.layers;
                    for (int j = 0; j < layers.Length; j++)
                    {
                        AnimatorStateMachine sm = layers[j].stateMachine;
                        ChildAnimatorState[] ams = sm.states;
                        for (int k = 0; k < ams.Length; k++)
                        {
                            var clipName = animatorObjects[i].name + "." + ams[k].state.name;
                            animList.Add(clipName);
                            animDic.Add(clipName, animatorObjects[i].gameObject);
                            animLayerDic.Add(clipName, j);
                        }
                    }
                }
            }
            var animationObjects = FindObjectsOfType<Animation>();
            for (int i = 0; i < animationObjects.Length; i++)
            {
                var animation = animationObjects[i];
                Debug.Log(animation.GetClipCount());
                foreach (AnimationState state in animation)
                {
                    var clipName = animationObjects[i].name + "." + state.name;
                    animList.Add(clipName);
                    animDic.Add(clipName, animationObjects[i].gameObject);
                }
            }
            return animList;
        }


        public static string GetAnimationJson(List<string> animList, int type, string programId)
        {
            AnimaJsonClass an = new AnimaJsonClass();
            an.programid = programId;
            an.cmd = type;
            an.anims = animList;
            string animJson = JsonConvert.SerializeObject(an);
            return animJson;
        }
    }

    [InitializeOnLoad]
    public class AutoAddScenes
    {
        static AutoAddScenes()
        {
            string path = "Assets";

            if (Directory.Exists(path))
            {
                DirectoryInfo direction = new DirectoryInfo(path);
                FileInfo[] files = direction.GetFiles("*.unity", SearchOption.AllDirectories);
                 EditorBuildSettingsScene[] scenes = new EditorBuildSettingsScene[files.Length];

                for (int i = 0; i < files.Length; i++)
                {
                    string scenePath = files[i].FullName;
                    var split_arr = Regex.Split(scenePath, "Assets", RegexOptions.IgnoreCase);
                    var file_path = "Assets" + split_arr[1];
                    scenes[i] = new EditorBuildSettingsScene(file_path, true);
                }
                EditorBuildSettings.scenes = scenes; 
            }            
         }
    }

    public class SceneJsonClass
    {
        public string programid;
        public int cmd;
        public List<string> levels = new List<string>();
        public string cur;
    }

    public class AnimaJsonClass
    {
        public string programid;
        public int cmd;
        public List<string> anims = new List<string>();
    }
}