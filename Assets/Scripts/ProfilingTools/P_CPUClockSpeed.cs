using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="GFLOPS_CPUClockSpeedProflie", menuName ="Stressor/ProfilingTool/CPUClockSpeedProfile")]
public class P_CPUClockSpeed : ProfilingTool
{
    public int iterations = 10000000;

    internal override float Profile()
    {
        float startTime = Time.realtimeSinceStartup;

        for (int i = 0; i < iterations; i++)
        {
            float x = Mathf.Sin(i * Mathf.PI);
            float y = Mathf.Cos(i * Mathf.PI * 0.5f);
            float z = Mathf.Sqrt(x * x + y * y);
        }

        float endTime = Time.realtimeSinceStartup;
        float elapsedTime = endTime - startTime;

        Debug.Log(elapsedTime);
        // Assuming 3 floating-point operations per iteration (Sin, Cos, Sqrt)
        float operationsPerSecond = (float)iterations * 3 / elapsedTime;

        return operationsPerSecond/1000000;
    }
}
