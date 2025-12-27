using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static TestControl;

[RequireComponent(typeof(TestControl))]
public class AutoTest : MonoBehaviour
{
    public TestControl TestControl;

    public float initialIntensity = 0.1f;
    public int maxPrecision = 1; // Maximum number of decimal places

    public bool autoTest = false;

    public float minExecutionTime = 0.2f;
    private float maxIntensity;

    float startTime;
    float endTime;
    float executionTime;
    bool incrementPower;
    bool testing;

    float intensity;
    int precision;
    int peakPrecision;
    float iterationLoop;
    

    // Update is called once per frame
    void Update()
    {
        if (autoTest)
        {
            foreach (ControlStressTest test in TestControl.controlStressTests)
            {
                StartTesting(test);
                autoTest = false;
            }
        }
    }


    public void StartTesting(ControlStressTest test)
    {
        intensity = initialIntensity;
        precision = 0;
        iterationLoop = maxPrecision;
        incrementPower =true;
        testing = true;


        while (testing)
        {
            startTime = Time.realtimeSinceStartup;
            test.stressTest.Trigger(intensity, TestControl.globalVariables);
            RefineIntesity(startTime);

            test.lastAutoTest = intensity;

            DebugStats();
            if (intensity == iterationLoop)
            { testing = false; }
            iterationLoop = intensity;

        }
            

    }

    private void DebugStats()
    {
        Debug.Log("precision" + precision);
        Debug.Log("intenstiy" + intensity);
        Debug.Log("Execution Time" + executionTime);
    }

    void RefineIntesity(float startTime)
    {
        endTime = Time.realtimeSinceStartup;

        executionTime = endTime - startTime;

        if (executionTime <= minExecutionTime)
        {
            // Update max intensity and increase precision
            maxIntensity = intensity;
            precision ++;

            intensity += Mathf.Pow(10, precision);
            peakPrecision = Mathf.Max(precision, peakPrecision);
        }
        else if (executionTime > minExecutionTime && precision >= peakPrecision - maxPrecision)
        {
            // Rollback intensity and decrease precision
            intensity -= Mathf.Pow(10, precision - 1)*9;
            precision = Mathf.Max(precision - 1, 0);
            
        }

    }


    // Start is called before the first frame update
    void Awake()
    {
        TestControl = GetComponent<TestControl>();
    }


}
