using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace HeXrPluginsDLL
{
    public class AutoExportImpotLayer : AssetPostprocessor
    {
        private static string[] _testLayerArr = { "UnBackRenderLayer", "FrontRenderLayer" };
        private static string[] _testTagArr = { };

        private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
        {
            foreach (string s in importedAssets)
            {
                if (s.Equals("Assets/Scripts/Utility/AutoExportImpotLayer.cs"))
                {
                    foreach (string tag in _testTagArr)
                    {
                        AddTag(tag);
                    }
                    foreach (string layer in _testLayerArr)
                    {
                        AddLayer(layer);

                    }
                    return;
                }
            }
        }

        public static int GetLayerNum(string layer)
        {
            SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/Tagmanager.asset"));
            SerializedProperty it = tagManager.GetIterator();
            while (it.NextVisible(true))
            {
                if (it.name == "layers")
                {
                    for (int i = 0; i < it.arraySize; i++)
                    {
                        SerializedProperty sp = it.GetArrayElementAtIndex(i);
                        if (sp.stringValue.Equals(layer))
                        {
                            return i;
                        }
                    }
                }
            }
            return -1;
        }

        static bool IsHasLayer(string layer)
        {
            SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/Tagmanager.asset"));
            SerializedProperty it = tagManager.GetIterator();
            while (it.NextVisible(true))
            {
                if (it.name == "layers")
                {
                    for (int i = 0; i < it.arraySize; i++)
                    {
                        SerializedProperty sp = it.GetArrayElementAtIndex(i);
                        if (!string.IsNullOrEmpty(sp.stringValue))
                        {
                            if (sp.stringValue.Equals(layer))
                            {
                                sp.stringValue = string.Empty;
                                tagManager.ApplyModifiedProperties();
                            }
                        }
                    }
                }
            }
            for (int i = 0; i < UnityEditorInternal.InternalEditorUtility.layers.Length; i++)
            {
                if (UnityEditorInternal.InternalEditorUtility.layers[i].Contains(layer))
                    return true;
            }
            return false;
        }

        static bool IsHasTag(string tag)
        {
            for (int i = 0; i < UnityEditorInternal.InternalEditorUtility.tags.Length; i++)
            {
                if (UnityEditorInternal.InternalEditorUtility.tags[i].Contains(tag))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Ìí¼Ólayer
        /// </summary>
        /// <param name="layer"></param>
        private static void AddLayer(string layer)
        {
            if (!IsHasLayer(layer))
            {
                SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset"));
                SerializedProperty it = tagManager.GetIterator();
                while (it.NextVisible(true))
                {
                    if (it.name == "layers")
                    {
                        for (int i = 0; i < it.arraySize; i++)
                        {
                            if (i == 0 || i == 1 || i == 2 || i == 4 || i == 5)
                            {
                                continue;
                            }
                            SerializedProperty dataPoint = it.GetArrayElementAtIndex(i);
                            if (string.IsNullOrEmpty(dataPoint.stringValue))
                            {
                                dataPoint.stringValue = layer;
                                tagManager.ApplyModifiedProperties();
                                return;
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Ìí¼Ótag
        /// </summary>
        /// <param name="tag"></param>
        private static void AddTag(string tag)
        {
            if (!IsHasTag(tag))
            {
                SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
                SerializedProperty it = tagManager.GetIterator();
                while (it.NextVisible(true))
                {
                    if (it.name == "tags")
                    {
                        for (int i = 0; i < it.arraySize; i++)
                        {
                            SerializedProperty dataPoint = it.GetArrayElementAtIndex(i);
                            if (string.IsNullOrEmpty(dataPoint.stringValue))
                            {
                                dataPoint.stringValue = tag;
                                tagManager.ApplyModifiedProperties();
                                return;
                            }
                        }
                    }
                }
            }
        }
    }
}
