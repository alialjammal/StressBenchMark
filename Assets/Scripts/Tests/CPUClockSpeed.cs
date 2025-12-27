using UnityEngine;

[CreateAssetMenu(fileName = " Test Custom Script", menuName ="Stressor/Tests/CPUClockSpeed")]
public class CPUClockSpeed : StressTest
{
    internal override void Trigger(float loopIterations, GlobalVariables globalVariables)
    {
        float result = 0f;
        for (int i = 0; i < loopIterations; i++)
        {
            result += Mathf.Sin(i * Mathf.PI) * Mathf.Cos(i * Mathf.PI * 0.5f);
        }
    }
}