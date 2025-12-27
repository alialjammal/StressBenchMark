using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GlobalVariables", menuName = "Stressor/GlobalVariablesPreset")]
public class GlobalVariables : ScriptableObject
{
    [SerializeField] internal int cacheArraySize = 100000;
}
