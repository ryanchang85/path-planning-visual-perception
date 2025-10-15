using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ModelConfig : MonoBehaviour
{
    public UIModelConfig[] configList;

    public UIModelConfig GetConfig(int index)
    {
        if (index >= 0 && index < configList.Length)
        {
            return configList[index];
        }

        return null;
    }
}

[System.Serializable]
public class UIModelConfig
{
    public string title;
    public string content;
    public GameObject model;
}