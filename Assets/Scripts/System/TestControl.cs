using System.Collections.Generic;
using UnityEngine;

public class TestControl : MonoBehaviour
{
    public List<ControlStressTest> controlStressTests ;

    [SerializeField]
    internal GlobalVariables globalVariables ;

    private void Update()
    {
        foreach (var test in controlStressTests)
        {
            test.testName = test.stressTest.name;
            if (test.triggerValue > 0 && test.perFrame)
            {
                test.stressTest.Trigger(test.triggerValue, globalVariables);
            }
        }
    }
    private void FixedUpdate()
    {
        foreach (var test in controlStressTests)
        {
            test.testName = test.stressTest.name;
            if (test.triggerValue > 0 && !test.perFrame)
            {
                test.stressTest.Trigger(test.triggerValue,globalVariables);
            }
        }
    }

    [System.Serializable]
    public class ControlStressTest
    {
        public string testName;
        public StressTest stressTest;
        public float triggerValue;
        public bool perFrame;
        public float lastAutoTest;
    }
}