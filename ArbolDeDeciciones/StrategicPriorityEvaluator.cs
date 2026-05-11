// File: StrategicPriorityEvaluator.cs
using System.Collections.Generic;
using UnityEngine;

public class StrategicPriorityEvaluator : MonoBehaviour
{
    public Dictionary<string, bool> priorities = new Dictionary<string, bool>();

    void Awake()
    {
        priorities["Resources"] = true;
        priorities["Survival"] = false;
        priorities["Build"] = false;
        priorities["Attack"] = false;
    }

    public bool IsPriorityActive(string key)
    {
        return priorities.ContainsKey(key) && priorities[key];
    }
}
