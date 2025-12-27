using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = " CachePerformance", menuName = "Stressor/Tests/CachePerformance")]
public class CachePerformance : StressTest
{
    
    private int[] array;
    bool initializedArray = false;

    float sequentialTime;

    internal override void Trigger(float accessIterations, GlobalVariables globalVariables)
    {
        if (!initializedArray)
        {
            InitializeArray(globalVariables);
            initializedArray = true;
        }

        sequentialTime = Time.realtimeSinceStartup;
        for (int i = 0; i < accessIterations; i++)
        {
            // Access array elements in a non-sequential order to induce cache misses
            int index = i % globalVariables.cacheArraySize;
            int value = array[index];
        }
        sequentialTime = Time.realtimeSinceStartup - sequentialTime;
        Debug.Log(sequentialTime);
    }

    // Start is called before the first frame update
    void InitializeArray(GlobalVariables globalVariables)
    {
        array = new int[globalVariables.cacheArraySize];
        for (int i = 0; i < globalVariables.cacheArraySize; i++)
        {
            array[i] = i;
        }
    }
}
